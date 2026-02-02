# Pre-Commit Security Checklist

## ? Run These Commands Before Committing

### 1. Verify Git Status
```bash
cd "C:\Users\Divexi\source\repos\WebApp_Portfolio"
git status
```

**Expected: Should NOT see:**
- ? `appsettings.Secrets.json`
- ? `.env` or `.env.local`
- ? `docker-compose.override.yml`
- ? Any `.pfx` or `.key` files

### 2. Check for Secrets in Tracked Files
```bash
# Check appsettings.json has empty keys
cat WebApp_Portfolio/appsettings.json | grep -E "SiteKey|SecretKey"
```
**Expected Output:**
```json
    "SiteKey": "",
    "SecretKey": "",
```

### 3. Search for Potential Hardcoded Secrets
```bash
# Search for common secret patterns (should only find templates)
git diff HEAD | grep -iE "password|secret|key" | grep -v "SiteKey.*\"\"|SecretKey.*\"\""
```
**Expected:** No output (or only empty placeholders)

### 4. Verify gitignore is working
```bash
# Should confirm these files are ignored
git check-ignore -v WebApp_Portfolio/appsettings.Secrets.json
git check-ignore -v .env
git check-ignore -v docker-compose.override.yml
```
**Expected:** All three should show they're ignored

---

## ? Safe to Commit - Files Being Added

### New Authentication Files (SAFE)
- ? Login pages (no secrets)
- ? 2FA pages (no secrets)
- ? Account management pages (no secrets)
- ? Identity layout (no secrets)

### New Configuration Files (SAFE)
- ? `docker-compose.yml` - Base config, no secrets
- ? `.env.template` - Template only, no real values
- ? `docker-compose.override.yml.example` - Example, not used
- ? `Dockerfile` - Build instructions, no secrets
- ? `.dockerignore` - Explicitly excludes secrets

### Modified Files (SAFE)
- ? `appsettings.json` - Empty placeholders for secrets
- ? `Program.cs` - Loads secrets from external files (not hardcoded)
- ? `.gitignore` - **PROTECTS** secrets

---

## ? Files That Should NEVER Be Committed

These are automatically excluded by `.gitignore`:
- ? `appsettings.Secrets.json` (your actual secrets)
- ? `appsettings.Production.json` (production config)
- ? `.env` (Docker secrets)
- ? `.env.local` (local overrides)
- ? `docker-compose.override.yml` (Docker secrets)
- ? `*.pfx` (SSL certificates)
- ? `*.key` (Private keys)

---

## ?? Ready to Commit

If all checks pass, you're safe to commit:

```bash
# Stage all changes
git add .

# Commit with descriptive message
git commit -m "Add authentication system with reCAPTCHA and 2FA support

- Implemented ASP.NET Identity with role-based access control
- Added reCAPTCHA verification for login
- Configured Two-Factor Authentication with Microsoft Authenticator
- Created Account Management pages with consistent admin styling
- Added Docker support with secure secrets management
- Configured Azure Key Vault integration (optional)
- All secrets properly gitignored and secured"

# Push to GitHub
git push origin master
```

---

## ?? Post-Commit Actions

### On Each New Machine

1. **Clone the repository**
   ```bash
   git clone https://github.com/zaynedoc/WebApp_Portfolio
   cd WebApp_Portfolio
   ```

2. **Create your secrets file** (Choose one method)

   **Method A: Manual File Creation**
   ```bash
   # Create appsettings.Secrets.json
   cat > WebApp_Portfolio/appsettings.Secrets.json << 'EOF'
   {
     "Recaptcha": {
       "SiteKey": "your-actual-site-key-here",
       "SecretKey": "your-actual-secret-key-here"
     }
   }
   EOF
   ```

   **Method B: Docker Environment Variables**
   ```bash
   # Create .env file
   cp .env.template .env
   # Edit .env with your actual secrets
   nano .env
   ```

   **Method C: Azure Key Vault** (Recommended)
   ```bash
   # Just login to Azure
   az login
   # Set environment variable
   export AZURE_KEY_VAULT_ENDPOINT=https://kv-portfolio-<id>.vault.azure.net/
   ```

3. **Run the application**
   ```bash
   # Local development
   dotnet run --project WebApp_Portfolio

   # OR with Docker
   docker-compose up -d
   ```

---

## ?? Security Best Practices Summary

### DO ?
- ? Use `appsettings.Secrets.json` for local development
- ? Use `.env` files for Docker (gitignored)
- ? Use Azure Key Vault for production
- ? Use password managers to share secrets securely
- ? Rotate secrets regularly
- ? Use different secrets for dev/staging/production
- ? Enable 2FA on all admin accounts

### DON'T ?
- ? Commit secrets to Git
- ? Email or message secrets
- ? Share secrets via unencrypted channels
- ? Hardcode secrets in source files
- ? Reuse production secrets in development
- ? Share your `.env` or `.Secrets.json` files publicly

---

## Questions Before SIEM Integration?

When you're ready to integrate your SIEM:
1. How will services authenticate with each other?
2. Shared database or separate databases?
3. Subdomain routing (nginx/Traefik)?
4. Log aggregation strategy?
5. Monitoring and alerting setup?

I'm here to help when you're ready! ??
