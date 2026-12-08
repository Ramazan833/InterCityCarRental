# Security configuration

For local ASP.NET Core development, configure User Secrets. Pass fresh values through your local secret tooling.

- `ConnectionStrings:DefaultConnection` supplies the MySQL connection.
- `BootstrapAdmin:Password` is optional and used only to create the initial administrator.
- `Geoapify:ApiKey` supplies the server-side maps credential.

In a deployed environment, inject the corresponding environment variables from the deployment secret store. GitHub Actions deployments can map GitHub repository or environment secrets to these variables. The `.env.example` lists the names. ASP.NET Core reads the process environment directly.

Restrict the Geoapify key to known server egress IPs where available. The map endpoints validate inputs and limit traffic per connection IP. If deployment sits behind a reverse proxy, configure trusted forwarded headers before applying IP-based limits.

Install the optional local secret scan with `pre-commit install` after installing pre-commit and Go. The hook scans staged changes with Gitleaks and redacts its output.
