# Deploy an API update on Linux

Use deploy.sh to update an existing Linux x64 installation. The script expects an installed
`demo-api.service` running from a regular directory at `/opt/demo-api`. The server needs the ASP.NET Core 10 runtime,
Bash, `flock`, `unzip`, `curl`, and systemd.

## Publish and upload

Check that appsettings.Production.json contain the server's SNI hostname and certificate
paths. Each release replaces the application directory. Keep certificates, service secrets, logs, and persistent data
outside it.

From the repository root, publish the ZIP and copy it and the deployment script to the server.
Replace `deploy@your-server` with your SSH destination.

```bash
./publish.sh
scp artifacts/demo-linux-x64.zip deploy.sh deploy@your-server:~/
```

## Run the update

Keep the ZIP beside `deploy.sh` on the server and run the following from the upload directory. Replace `api.example.com` with the hostname covered by the production certificate.

```bash
sudo bash deploy.sh api.example.com
```

Review the displayed paths and enter `y` or `yes` to deploy. Press Enter to cancel.
Use a trusted ZIP. The script locks out concurrent deployments and extracts the archive into a fresh directory under
`/opt` while the current service continues serving requests.
Downtime begins when it stops the service to switch directories and start the new release.

The script then requests `https://api.example.com/` using the supplied hostname and a connection to `127.0.0.1:443`.
This checks the local HTTPS endpoint, including SNI and certificate validation. On success, the script prints the
path to the previous release. Keep that directory until you are ready to remove it.

## If deployment fails

An extraction failure leaves the installed release in place. The staging directory printed before extraction
remains available for inspection and manual cleanup. If startup or the HTTPS check fails, the script exits with an error
and leaves the new release installed. Check the service status and recent logs:

```bash
sudo systemctl status demo-api.service --no-pager
sudo journalctl -u demo-api.service -n 100 --no-pager
```

Migrations may already have changed the database. Fix the new release or its configuration and restart the service,
or deploy a corrected ZIP compatible with the current schema. You can rerun the script with an inactive service.
If the directory switch itself was interrupted, check the printed staging directory and complete the move of
`new` to `/opt/demo-api` if the installation path is missing.
