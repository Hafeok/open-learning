#!/usr/bin/env bash
# Fundament on the home network. One file, two jobs:
#
#   sudo bash fundament.sh server          on the Ubuntu server (arm64 or x64)
#   bash fundament.sh enhed <server-ip>    on each Ubuntu device with Chromium
#
# Both can be run again. The server only hands out files: nothing about the children is sent to it, and it
# writes no access log.
set -euo pipefail

# The name is part of the address, and the browser keeps progress per address. Never change it after first use.
NAME=fundament.local
SOURCE=https://github.com/Hafeok/open-learning.git
BRANCH=published
ETC=/etc/fundament
VAR=/var/lib/fundament

die() { echo "FEJL: $*" >&2; exit 1; }
fingerprint() { openssl x509 -in "$1" -noout -fingerprint -sha256 | cut -d= -f2; }

install_server() {
    [ "$(id -u)" = 0 ] || die "Kør med sudo: sudo bash $0 server"
    if [ ! -f /etc/systemd/system/fundament-web.service ] && ss -Hltn '( sport = :80 or sport = :443 )' | grep -q .; then
        die "Port 80 eller 443 er allerede i brug på serveren. Intet er ændret."
    fi

    echo "1/4  Henter programmer fra Ubuntu"
    local had_caddy=yes
    dpkg -s caddy >/dev/null 2>&1 || had_caddy=no
    apt-get update -qq
    DEBIAN_FRONTEND=noninteractive apt-get install -y -qq caddy avahi-daemon avahi-utils git openssl iproute2 >/dev/null
    # The package starts a web server of its own. Ours has its own service and configuration.
    [ "$had_caddy" = yes ] || systemctl disable --now caddy

    echo "2/4  Laver bruger og certifikat"
    id fundament >/dev/null 2>&1 || useradd --system --home-dir "$VAR" --shell /usr/sbin/nologin fundament
    install -d "$ETC"
    install -d -o fundament -g fundament "$VAR" "$VAR/site" "$VAR/site/releases" "$VAR/caddy" "$VAR/guide"
    install -d -m 700 -o fundament -g fundament "$VAR/ca"
    create_root_certificate
    write_configuration
    write_guide

    echo "3/4  Henter app og indhold"
    systemctl daemon-reload
    systemctl start fundament-update.service || die "Kunne ikke hente app'en. Se: journalctl -u fundament-update"

    echo "4/4  Starter"
    systemctl enable --now avahi-daemon fundament-update.timer >/dev/null 2>&1
    systemctl enable fundament-web fundament-name >/dev/null 2>&1
    systemctl restart fundament-web fundament-name
    if command -v ufw >/dev/null && ufw status | grep -q '^Status: active'; then
        ufw allow 80,443/tcp >/dev/null
        ufw allow 5353/udp >/dev/null
    fi

    local ip
    ip=$(address)
    curl -fsS -o /dev/null --retry 10 --retry-connrefused --cacert "$VAR/ca/root.crt" --resolve "$NAME:443:$ip" "https://$NAME/" ||
        die "App'en svarer ikke. Se: journalctl -u fundament-web"
    cat <<END

Færdig. App'en kører på https://$NAME

  iPad:          åbn http://$ip i Safari, og følg siden
  Ubuntu og Pi:  bash fundament.sh enhed $ip

Giv serveren en fast IP-adresse i routeren: $ip
Certifikatets fingeraftryk:
  $(fingerprint "$VAR/ca/root.crt")
END
}

address() { ip -4 route get 1.1.1.1 | sed -n 's/.* src \([0-9.]*\).*/\1/p'; }

# Made once. The constraint means that the certificate can vouch for this one name and nothing else, so a stolen
# key cannot be used against other sites on the devices that trust it.
create_root_certificate() {
    [ -f "$VAR/ca/root.crt" ] && return
    openssl req -x509 -newkey ec -pkeyopt ec_paramgen_curve:P-256 -noenc -sha256 -days 3650 \
        -subj "/CN=Fundament hjemme" \
        -addext "basicConstraints=critical,CA:TRUE" \
        -addext "keyUsage=critical,keyCertSign,cRLSign" \
        -addext "nameConstraints=critical,permitted;DNS:$NAME,excluded;IP:0.0.0.0/0.0.0.0,excluded;IP:0:0:0:0:0:0:0:0/0:0:0:0:0:0:0:0" \
        -keyout "$VAR/ca/root.key" -out "$VAR/ca/root.crt.new" 2>/dev/null
    chown fundament:fundament "$VAR/ca/root.key" "$VAR/ca/root.crt.new"
    mv "$VAR/ca/root.crt.new" "$VAR/ca/root.crt"
}


write_configuration() {
    cat > "$ETC/Caddyfile" <<END
{
	admin off
	auto_https disable_redirects
	skip_install_trust
	storage file_system $VAR/caddy
	pki {
		ca local {
			root {
				format pem_file
				cert $VAR/ca/root.crt
				key $VAR/ca/root.key
			}
		}
	}
}

https://$NAME {
	tls internal
	root * $VAR/site/current
	header Cache-Control no-cache
	header X-Content-Type-Options nosniff
	header Referrer-Policy no-referrer
	# Pages are drawn by the app. A missing file must stay a 404, or the app would take a page for content.
	@page {
		not file
		not path_regexp \.[^/]+\$
	}
	rewrite @page /index.html
	file_server {
		precompressed br gzip
	}
}

# Only the guide and the certificate. The app itself needs https.
:80 {
	root * $VAR/guide
	header Cache-Control no-cache
	file_server
}
END

    cat > "$ETC/update.sh" <<'END'
#!/usr/bin/env bash
# Fetches the site that GitHub built from main after the tests passed, and switches to it in one step.
set -euo pipefail
cd /var/lib/fundament/site
[ -d repo.git ] || git init -q --bare repo.git
git -C repo.git fetch -q --depth 1 "$FUNDAMENT_SOURCE" "+$FUNDAMENT_BRANCH:site"
version=$(git -C repo.git rev-parse site)
[ "$(readlink current || true)" != "releases/$version" ] || exit 0

rm -rf releases/new
mkdir releases/new
git -C repo.git archive site | tar -x -C releases/new
for file in index.html service-worker.js content/manifest.json; do
    [ -s "releases/new/$file" ] || { echo "The new site has no $file. Keeping the old one." >&2; exit 1; }
done
rm -rf "releases/$version"
mv releases/new "releases/$version"
touch "releases/$version"
ln -sfn "releases/$version" next
mv -T next current
echo "Now serving $version"

# Keep the two before it.
ls -1dt releases/*/ | tail -n +4 | xargs -r rm -rf --
git -C repo.git gc -q --prune=now
END

    # A name of its own, so the server can keep its host name. iPads look up .local names this way.
    cat > "$ETC/name.sh" <<'END'
#!/usr/bin/env bash
set -euo pipefail
address() { ip -4 route get 1.1.1.1 | sed -n 's/.* src \([0-9.]*\).*/\1/p'; }
ip=$(address)
avahi-publish -a -R "$FUNDAMENT_NAME" "$ip" &
trap 'kill $! 2>/dev/null || true' EXIT
# When the address changes, systemd starts this again with the new one.
while kill -0 $! 2>/dev/null && [ "$(address)" = "$ip" ]; do sleep 30; done
exit 1
END

    cat > /etc/systemd/system/fundament-web.service <<END
[Unit]
Description=Fundament: app and content on the home network
After=network-online.target
Wants=network-online.target

[Service]
User=fundament
ExecStart=/usr/bin/caddy run --config $ETC/Caddyfile --adapter caddyfile
Environment=HOME=$VAR/caddy
Restart=always
RestartSec=5
AmbientCapabilities=CAP_NET_BIND_SERVICE
CapabilityBoundingSet=CAP_NET_BIND_SERVICE
NoNewPrivileges=true
ProtectSystem=strict
ProtectHome=true
PrivateTmp=true
ReadWritePaths=$VAR/caddy

[Install]
WantedBy=multi-user.target
END

    cat > /etc/systemd/system/fundament-update.service <<END
[Unit]
Description=Fundament: fetch the newest app and content
After=network-online.target
Wants=network-online.target

[Service]
Type=oneshot
User=fundament
ExecStart=/bin/bash $ETC/update.sh
Environment=HOME=$VAR/site
Environment=FUNDAMENT_SOURCE=$SOURCE
Environment=FUNDAMENT_BRANCH=$BRANCH
NoNewPrivileges=true
ProtectSystem=strict
ProtectHome=true
PrivateTmp=true
ReadWritePaths=$VAR/site
InaccessiblePaths=$VAR/ca $VAR/caddy
END

    cat > /etc/systemd/system/fundament-update.timer <<END
[Unit]
Description=Fundament: look for a new app and content every ten minutes

[Timer]
OnBootSec=1min
OnUnitActiveSec=10min

[Install]
WantedBy=timers.target
END

    cat > /etc/systemd/system/fundament-name.service <<END
[Unit]
Description=Fundament: announce $NAME on the home network
After=avahi-daemon.service network-online.target
Requires=avahi-daemon.service
Wants=network-online.target

[Service]
User=fundament
ExecStart=/bin/bash $ETC/name.sh
Environment=FUNDAMENT_NAME=$NAME
Restart=always
RestartSec=5
NoNewPrivileges=true
ProtectSystem=strict
ProtectHome=true
PrivateTmp=true
InaccessiblePaths=$VAR/ca

[Install]
WantedBy=multi-user.target
END
}

write_guide() {
    install -m 644 "$VAR/ca/root.crt" "$VAR/guide/fundament.crt"
    cat > "$VAR/guide/index.html" <<END
<!DOCTYPE html>
<html lang="da">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Gør enheden klar til Fundament</title>
<style>
body{font:20px/1.5 system-ui,sans-serif;max-width:40rem;margin:2rem auto;padding:0 1rem;color:#231a2c}
li{margin:.6rem 0}
a.button{display:inline-block;padding:.7rem 1.2rem;border:3px solid #231a2c;border-radius:14px;color:inherit;font-weight:700;text-decoration:none}
code{overflow-wrap:anywhere;font-size:.8em}
</style>
<h1>Gør enheden klar til Fundament</h1>
<p>Det gøres én gang pr. enhed, af en forælder.</p>
<h2>iPad</h2>
<ol>
<li>Åbn denne side i Safari, og hent certifikatet. Svar ja til at hente profilen.<br><a class="button" href="fundament.crt">Hent certifikat</a></li>
<li>Åbn <b>Indstillinger</b>, tryk på den hentede profil øverst, og installer den.</li>
<li>Gå til <b>Generelt</b>, <b>Om</b>, <b>Indst. til certifikatgodkendelse</b>, og slå <b>Fundament hjemme</b> til.</li>
<li>Åbn <a href="https://$NAME">https://$NAME</a> i Safari, tryk på Del, og vælg <b>Føj til hjemmeskærm</b>.</li>
<li>Brug altid ikonet på hjemmeskærmen. Fremskridt i Safari og i ikonet er to forskellige steder.</li>
</ol>
<h2>Ubuntu og Raspberry Pi</h2>
<p>Kør <code>bash fundament.sh enhed</code> efterfulgt af serverens IP-adresse. Åbn derefter https://$NAME i Chromium.</p>
<h2>Kontrol</h2>
<p>Certifikatet kan kun bruges til $NAME. Fingeraftrykket (SHA-256) skal være det samme, som serveren viste ved installationen:</p>
<p><code>$(fingerprint "$VAR/ca/root.crt")</code></p>
</html>
END
    chmod 644 "$VAR/guide/index.html"
}

prepare_device() {
    local ip=${1:-}
    [[ $ip =~ ^[0-9]+(\.[0-9]+){3}$ ]] || die "Skriv serverens IP-adresse: bash $0 enhed 192.168.1.20"
    [ "$(id -u)" != 0 ] || die "Kør uden sudo, som den bruger børnene er logget ind med. Scriptet spørger selv om adgangskoden."

    if ! command -v certutil >/dev/null || ! command -v curl >/dev/null; then
        sudo apt-get update -qq
        sudo apt-get install -y -qq libnss3-tools curl >/dev/null
    fi
    local certificate
    certificate=$(mktemp)
    trap 'rm -f "$certificate"' RETURN
    curl -fsS "http://$ip/fundament.crt" -o "$certificate" || die "Serveren svarer ikke på http://$ip"
    echo "Certifikatets fingeraftryk:"
    echo "  $(fingerprint "$certificate")"
    read -rp "Er det det samme, som serveren viste? (j/n) " answer </dev/tty
    [ "$answer" = j ] || die "Stoppet. Intet er ændret."

    # Chromium from snap cannot look up .local names, so the address goes in the hosts file.
    sudo sed -i "/[[:space:]]$NAME\$/d" /etc/hosts
    echo "$ip $NAME" | sudo tee -a /etc/hosts >/dev/null

    # Chromium has its own list of certificates, in a different place for the snap.
    local store stores=("$HOME/.pki/nssdb")
    if [ -d "$HOME/snap/chromium" ] || snap list chromium >/dev/null 2>&1; then
        stores+=("$HOME/snap/chromium/current/.pki/nssdb")
    fi
    [ ! -d "$HOME/.local/share/pki/nssdb" ] || stores+=("$HOME/.local/share/pki/nssdb")
    for store in "${stores[@]}"; do
        mkdir -p "$store" || die "Åbn Chromium én gang, og prøv igen."
        [ -f "$store/cert9.db" ] || certutil -d "sql:$store" -N --empty-password
        certutil -d "sql:$store" -D -n fundament 2>/dev/null || true
        certutil -d "sql:$store" -A -t "C,," -n fundament -i "$certificate"
    done
    echo "Færdig. Luk Chromium helt, og åbn https://$NAME"
}

case "${1:-}" in
    server) install_server ;;
    enhed) prepare_device "${2:-}" ;;
    *) die "Skriv 'server' eller 'enhed': sudo bash $0 server, eller bash $0 enhed <server-ip>" ;;
esac
