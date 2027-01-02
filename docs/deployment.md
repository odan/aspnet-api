# Publish an API update for Linux

Before publishing, check that `appsettings.Production.json` contains the server's SNI hostname and certificate paths.
The server needs the ASP.NET Core 10 runtime.

From the repository root, publish the ZIP and upload it to the server. Replace `deploy@your-server` with your SSH
destination.

```bash
./publish.sh
```

## Deploy directly with rsync

After running `./publish.sh`, replace `x.x.x.x` with your server's IP address. 

Keep persistent data outside `/opt/myapp/`. The `--delete` option removes remote files missing from the local
publish directory.

```bash
rsync -avz --delete -e "ssh -4 -p 22022" ./src/bin/Release/net10.0/linux-x64/publish/ user@x.x.x.x:/opt/myapp/ &&
    ssh -4 -p 22 -l user x.x.x.x systemctl restart myapp
```
