# Local secrets

Set `ConnectionStrings__DefaultConnection` in your local environment or hosting secret store before starting the application. For local development, ASP.NET Core User Secrets with the key `ConnectionStrings:DefaultConnection` is another option after running `dotnet user-secrets init`. Never commit the real connection string.

If there is no administrator yet and the app needs one, provide a unique password via the environment variable `BootstrapAdmin__Password` for the first startup. This only creates the initial administrator; it does not reset existing accounts. Remove that environment variable after bootstrap. Reset any administrator that was created with the old default password.

Use `dotnet build` to regenerate the ignored build outputs.
