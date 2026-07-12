# Dev Environment Setup — Testing & Google Sign-In

This covers everything you need to get the project running on your machine and
be able to actually sign in and play. There's a back-and-forth step in the
middle where I (Dallas) need to register something on my end using info you
send me — that's expected, not something you're missing.

## 1. Prerequisites

- **Unity Hub**, then install Editor version **6000.4.2f1** through it
  (must match exactly, or the project may prompt to upgrade/behave differently).
  When installing, make sure the **Android Build Support** module is checked
  (along with its OpenJDK and Android SDK & NDK Tools sub-modules) — Unity Hub
  shows these as checkboxes during install.
- **Git**, to clone the repo.
- An **Android device** (phone/tablet) to actually test on. Google Sign-In
  does **not** work from inside the Unity Editor's Play Mode — it needs a real
  Android build installed on a device to test the actual sign-in flow.

## 2. Get the project

```
git clone https://github.com/ddwalters/Concept.git
```

Open it through **Unity Hub** (Add project from disk), not by double-clicking
a file directly — Hub will make sure the correct Editor version opens it.

You do **not** need to set up the backend/database yourself — the game talks
to the already-running server at `capi.hiileike.com`. Nothing to install or
run locally for that part.

## 3. Generate your own Android debug keystore, and get its SHA-1

Every machine that builds Android apps gets its own unique debug signing key.
Mine won't work for your builds — you need your own registered separately.

**If you already do Android dev and have a debug keystore**, skip straight to
the `keytool -list` command below using your existing one.

**If you don't have one yet**, generate it first:

**Windows (PowerShell):**
```powershell
$keystoreDir = "$env:USERPROFILE\.android"
if (-not (Test-Path $keystoreDir)) { New-Item -ItemType Directory -Path $keystoreDir | Out-Null }
keytool -genkeypair -v -keystore "$keystoreDir\debug.keystore" -alias androiddebugkey -storepass android -keypass android -keyalg RSA -keysize 2048 -validity 10000 -dname "CN=Android Debug,O=Android,C=US"
```

**Mac/Linux:**
```bash
mkdir -p ~/.android
keytool -genkeypair -v -keystore ~/.android/debug.keystore -alias androiddebugkey -storepass android -keypass android -keyalg RSA -keysize 2048 -validity 10000 -dname "CN=Android Debug,O=Android,C=US"
```

If `keytool` isn't found on your PATH, it ships inside Unity's install, e.g.:
`<Unity install path>/Editor/Data/PlaybackEngines/AndroidPlayer/OpenJDK/bin/keytool`

**Then, either way, get your SHA-1:**

**Windows:**
```powershell
keytool -list -v -keystore "$env:USERPROFILE\.android\debug.keystore" -alias androiddebugkey -storepass android -keypass android
```

**Mac/Linux:**
```bash
keytool -list -v -keystore ~/.android/debug.keystore -alias androiddebugkey -storepass android -keypass android
```

Look for the line starting `SHA1:` — it'll look like
`C1:70:A1:A8:AB:CA:0F:A4:8C:7A:CA:68:37:C6:14:3F:D2:74:15:82`.

## 4. Send me two things

1. **Your SHA-1** from the step above.
2. **The Gmail/Google account email** you'll actually sign in with in the game.

## 5. What I'll do with that (for reference — not your job)

- Add your SHA-1 as a second fingerprint on the project's Android OAuth
  client in Google Cloud Console (it supports multiple, so this doesn't
  touch mine).
- Add your Google account as a **test user** on the OAuth consent screen —
  required while the app is unverified; without this, Google will block
  sign-in for your account specifically, regardless of the SHA-1 being
  correct.

I'll let you know once both are done — no need to wait on anything else
before that.

## 6. Build & install on your device

Package name is already set correctly in the project (`com.hiileike.concept`)
— nothing to change there. In Unity:

- `File → Build Settings` → select **Android** as the platform (Switch
  Platform if it isn't already).
- `Build` (or `Build and Run` if your device is connected via USB with
  developer mode/USB debugging enabled) to produce and install the APK.

## 7. Signing in / your account

There's no separate "create an account" step — signing in with Google in the
game **is** account creation. The first time you sign in, the server
automatically creates your player record tied to that Google account. Signing
in again later just logs into the same one.

## Troubleshooting

- **Sign-in fails immediately / silently** — almost always means either your
  SHA-1 hasn't been added yet, or it doesn't match the keystore your build
  actually used. Double check you generated it from the exact keystore path
  Unity's using (Player Settings → Publishing Settings → Custom Keystore, if
  checked, points somewhere else).
- **"Access blocked" / consent screen refuses you** — means your account
  hasn't been added as a test user yet. That's on me to fix — ping me.
- **Works for Dallas, not for you, both SHA-1s registered** — check the
  package name in your build actually matches `com.hiileike.concept` (Player
  Settings → Android → Other Settings → Identification).
