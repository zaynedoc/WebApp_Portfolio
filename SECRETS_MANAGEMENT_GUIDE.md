# ?? Secrets Management & Deployment Guide

## Table of Contents
1. [Local Development Setup](#local-development-setup)
2. [Docker Deployment](#docker-deployment)
3. [Azure Key Vault Setup](#azure-key-vault-setup)
4. [Security Checklist](#security-checklist)
5. [Transferring Between Machines](#transferring-between-machines)

---

## Local Development Setup

### Current Setup (? Already Configured)
- `appsettings.json` - Committed to Git (contains NO secrets)
- `appsettings.Secrets.json` - **GITIGNORED** (contains your actual secrets)
- `.gitignore` - Properly configured to exclude secrets

### Your Secrets File Structure
```json
// appsettings.Secrets.json (NOT committed)
{
  "Recaptcha": {
    "SiteKey": "your-actual-site-key",
    "SecretKey": "your-actual-secret-key"
  }
}
```

---

## Docker Deployment

### Setup Steps

#### 1. Build Docker Image
```bash
# From repository root
docker-compose build
```

#### 2. Create Environment Files
```bash
# Copy template and fill in secrets
cp .env.template .env
nano .env  # Or use your preferred editor
```

#### 3. Run Application
```bash
# Start all services
docker-compose up -d

# View logs
docker-compose logs -f webapp

# Stop services
docker-compose down
```

#### 4. Database Migration
```bash
# Run migrations in container
docker-compose exec webapp dotnet ef database update

# Or create migration
docker-compose exec webapp dotnet ef migrations add InitialCreate
```

### Docker Secrets Security
- ? `.env` file is **GITIGNORED**
- ? `docker-compose.override.yml` is **GITIGNORED**
- ? Base `docker-compose.yml` contains NO secrets
- ? Secrets injected via environment variables at runtime

---

## Azure Key Vault Setup (RECOMMENDED for Production)

### Why Use Azure Key Vault?
1. **Centralized Management**: One source of truth for all secrets
2. **No File-Based Secrets**: Secrets never touch disk
3. **Automatic Sync**: All machines pull from same vault
4. **Audit Logging**: Track who accessed what secrets
5. **Rotation Support**: Easy to rotate secrets

### Setup Instructions

#### Step 1: Create Key Vault
```bash
# Login to Azure
az login

# Create resource group
az group create \
  --name rg-portfolio \
  --location eastus

# Create Key Vault
az keyvault create \
  --name kv-portfolio-<your-unique-id> \
  --resource-group rg-portfolio \
  --location eastus
```

#### Step 2: Add Secrets
```bash
# Add reCAPTCHA keys
az keyvault secret set \
  --vault-name kv-portfolio-<your-unique-id> \
  --name "Recaptcha--SiteKey" \
  --value "your-site-key"

az keyvault secret set \
  --vault-name kv-portfolio-<your-unique-id> \
  --name "Recaptcha--SecretKey" \
  --value "your-secret-key"

# Add database connection (double dashes for nested config)
az keyvault secret set \
  --vault-name kv-portfolio-<your-unique-id> \
  --name "ConnectionStrings--DefaultConnection" \
  --value "your-connection-string"
```

#### Step 3: Update Program.cs
```csharp
// Add to Program.cs after builder.Configuration.AddJsonFile

using Azure.Identity;
using Azure.Extensions.AspNetCore.Configuration.Secrets;

var keyVaultEndpoint = Environment.GetEnvironmentVariable("AZURE_KEY_VAULT_ENDPOINT");
if (!string.IsNullOrEmpty(keyVaultEndpoint))
{
    builder.Configuration.AddAzureKeyVault(
        new Uri(keyVaultEndpoint),
        new DefaultAzureCredential());
}
```

#### Step 4: Grant Access

**For Local Development:**
```bash
# Login with Azure CLI (uses your Azure account)
az login

# Set environment variable
export AZURE_KEY_VAULT_ENDPOINT=https://kv-portfolio-<your-unique-id>.vault.azure.net/
```

**For Production (Managed Identity):**
```bash
# Enable managed identity on Azure App Service
az webapp identity assign \
  --name your-webapp \
  --resource-group rg-portfolio

# Grant access to Key Vault
az keyvault set-policy \
  --name kv-portfolio-<your-unique-id> \
  --object-id <managed-identity-id> \
  --secret-permissions get list
```

---

## Security Checklist

### ? Before Committing to Git
- [ ] Run `git status` - verify no `.env` or `appsettings.Secrets.json` files
- [ ] Check `git diff` - ensure no secrets in modified files
- [ ] Review `.gitignore` - confirm secret files are listed
- [ ] Scan for hardcoded secrets - use `grep -r "SECRET\|PASSWORD\|KEY" .` (should only find templates)

### ? Docker Security
- [ ] `.env` file is gitignored
- [ ] `docker-compose.override.yml` is gitignored
- [ ] Secrets are passed as environment variables (not baked into image)
- [ ] Use multi-stage builds (secrets not in final image)
- [ ] Scan images for vulnerabilities: `docker scan webapp-portfolio`

### ? Production Security
- [ ] Use Azure Key Vault for secrets
- [ ] Enable HTTPS/TLS
- [ ] Set `ASPNETCORE_ENVIRONMENT=Production`
- [ ] Disable detailed error pages
- [ ] Enable request rate limiting
- [ ] Configure CORS properly
- [ ] Use strong database passwords
- [ ] Enable 2FA for admin accounts

---

## Transferring Between Machines

### Scenario 1: Personal Machine to Personal Machine

**Method A: Using appsettings.Secrets.json**
```bash
# Machine 1: Export secrets (SECURE METHOD)
# Use a password manager or encrypted file transfer

# Machine 2: Clone repo
git clone https://github.com/zaynedoc/WebApp_Portfolio
cd WebApp_Portfolio

# Machine 2: Create secrets file
cp WebApp_Portfolio/appsettings.Secrets.json.template WebApp_Portfolio/appsettings.Secrets.json
# Fill in your secrets manually
```

**Method B: Using Docker + .env**
```bash
# Machine 1: Don't commit .env!
# Transfer .env securely (encrypted USB, password manager, etc.)

# Machine 2: Clone repo
git clone https://github.com/zaynedoc/WebApp_Portfolio
cd WebApp_Portfolio

# Machine 2: Place .env file
# Copy from secure transfer method
cp /path/to/secure/.env .env

# Machine 2: Run Docker
docker-compose up -d
```

### Scenario 2: Using Azure Key Vault (BEST PRACTICE)

```bash
# Machine 1: Secrets already in Azure Key Vault
# Nothing to transfer!

# Machine 2: Clone repo
git clone https://github.com/zaynedoc/WebApp_Portfolio
cd WebApp_Portfolio

# Machine 2: Login to Azure
az login

# Machine 2: Set Key Vault endpoint
export AZURE_KEY_VAULT_ENDPOINT=https://kv-portfolio-<id>.vault.azure.net/

# Machine 2: Run application
dotnet run
# OR
docker-compose up -d
```

### Secure Transfer Methods

**? RECOMMENDED:**
1. **Password Manager** (1Password, Bitwarden, LastPass)
   - Store secrets in shared vault
   - Generate secure sharing links
   
2. **Azure Key Vault** (Best for production)
   - Secrets stored in cloud
   - No file transfers needed
   
3. **Encrypted Archive**
   ```bash
   # Create encrypted archive
   tar czf secrets.tar.gz .env appsettings.Secrets.json
   gpg -c secrets.tar.gz  # Enter passphrase
   
   # Transfer secrets.tar.gz.gpg
   # On new machine:
   gpg -d secrets.tar.gz.gpg > secrets.tar.gz
   tar xzf secrets.tar.gz
   ```

**? NEVER DO:**
- Email secrets
- Commit to Git
- Share via Slack/Discord/Teams
- Store in Google Drive/Dropbox unencrypted
- Hardcode in source files

---

## SIEM Integration Preparation

### Subdomain Setup Considerations

**Before integrating SIEM:**
1. **SSL Certificates**: Obtain wildcard cert for `*.yourdomain.com`
2. **Reverse Proxy**: Use Nginx/Traefik for subdomain routing
3. **Network Isolation**: Use Docker networks to segment services
4. **CORS Configuration**: Update CORS policy for cross-subdomain communication
5. **Authentication**: Implement JWT or OAuth2 for service-to-service auth

**Recommended Architecture:**
```
portfolio.yourdomain.com  ? Main Portfolio App
siem.yourdomain.com       ? SIEM Dashboard
api.yourdomain.com        ? Shared API Gateway
```

**Security for SIEM Connection:**
- Use API keys (stored in Key Vault)
- Implement rate limiting
- Enable HTTPS only
- Log all access attempts
- Use service accounts (not admin)

---

## Quick Reference Commands

### Git Operations
```bash
# Check what's being committed
git status
git diff

# Commit safely
git add .
git commit -m "Your message"
git push
```

### Docker Operations
```bash
# Build and run
docker-compose up --build -d

# View logs
docker-compose logs -f

# Stop everything
docker-compose down

# Remove volumes (CAUTION: deletes data)
docker-compose down -v
```

### Database Operations
```bash
# Migrations in Docker
docker-compose exec webapp dotnet ef migrations add MigrationName
docker-compose exec webapp dotnet ef database update

# Local development
dotnet ef migrations add MigrationName
dotnet ef database update
```

### Azure Key Vault Operations
```bash
# List secrets
az keyvault secret list --vault-name kv-portfolio-<id>

# Get secret value
az keyvault secret show --vault-name kv-portfolio-<id> --name Recaptcha--SiteKey

# Update secret
az keyvault secret set --vault-name kv-portfolio-<id> --name SecretName --value NewValue
```

---

## Support & Troubleshooting

### Common Issues

**1. "Connection string not found"**
- Ensure `.env` file exists with `DB_CONNECTION_STRING`
- Check environment variable is set: `echo $DB_CONNECTION_STRING`

**2. "Key Vault access denied"**
- Run `az login` to authenticate
- Check access policy: `az keyvault show --name kv-portfolio-<id>`

**3. "Docker build fails"**
- Check `.dockerignore` includes secrets
- Verify no secrets in source code
- Run `docker system prune` to clear cache

**4. "Secrets not loading"**
- Check file paths are correct
- Verify `appsettings.Secrets.json` is in correct directory
- Check `Program.cs` loads secret file

---

## Next Steps

1. **Immediate**: Commit current changes (secrets are protected)
2. **Short-term**: Set up Docker for local testing
3. **Medium-term**: Deploy to Azure with Key Vault
4. **Long-term**: Integrate SIEM as subdomain

**Questions to ask before SIEM integration:**
- What authentication method between services?
- Shared database or separate?
- API Gateway or direct communication?
- Logging/monitoring strategy?

