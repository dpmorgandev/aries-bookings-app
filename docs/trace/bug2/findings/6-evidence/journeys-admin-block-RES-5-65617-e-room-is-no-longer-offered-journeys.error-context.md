# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: journeys\admin-block.spec.ts >> RES-5 · an admin blocks Board Room 02/12/2026 13:00–16:00; Ben Carter’s Client call is listed first, then cancelled with the reason, and the room is no longer offered
- Location: journeys\admin-block.spec.ts:26:1

# Error details

```
Test timeout of 30000ms exceeded.
```

# Page snapshot

```yaml
- main [ref=e4]:
  - generic [ref=e5]:
    - heading "Sign in to Aries bookings" [level=1] [ref=e10]
    - region "Demo accounts" [ref=e12]:
      - heading "Demo accounts" [level=2] [ref=e13]
      - paragraph [ref=e14]: One click signs you in. No password needed.
      - generic [ref=e15]: Loading the demo accounts
      - list
    - region "Sign in with email and password" [ref=e20]:
      - heading "Sign in with email and password" [level=2] [ref=e21]
      - generic [ref=e22]:
        - generic [ref=e23]:
          - generic [ref=e24]: Email
          - textbox "Email" [ref=e25]
        - generic [ref=e26]:
          - generic [ref=e27]: Password
          - textbox "Password" [ref=e28]
        - button "Sign in with email" [ref=e30] [cursor=pointer]
```