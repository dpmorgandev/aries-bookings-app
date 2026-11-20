# Instructions

- Following Playwright test failed.
- Explain why, be concise, respect Playwright best practices.
- Provide a snippet of code with the fix, if possible.

# Test info

- Name: parity\admin-resource.spec.ts >> admin-resource · ready · 1440
- Location: support\suite.ts:19:7

# Error details

```
Test timeout of 30000ms exceeded.
```

# Page snapshot

```yaml
- generic [ref=e3]:
  - link "Skip to main content" [ref=e4] [cursor=pointer]:
    - /url: "#main-admin"
  - banner [ref=e5]:
    - link "Aries bookings" [ref=e6] [cursor=pointer]:
      - /url: /find
    - navigation "Primary" [ref=e7]:
      - list [ref=e8]:
        - listitem [ref=e9]:
          - link "Find" [ref=e10] [cursor=pointer]:
            - /url: /find
        - listitem [ref=e11]:
          - link "My bookings" [ref=e12] [cursor=pointer]:
            - /url: /bookings
        - listitem [ref=e13]:
          - link "All bookings" [ref=e14] [cursor=pointer]:
            - /url: /admin/bookings
        - listitem [ref=e15]:
          - link "Resources" [ref=e16] [cursor=pointer]:
            - /url: /admin/resources
        - listitem [ref=e17]:
          - link "Users" [ref=e18] [cursor=pointer]:
            - /url: /admin/users
        - listitem [ref=e19]:
          - link "Utilisation" [ref=e20] [cursor=pointer]:
            - /url: /admin/utilisation
        - listitem [ref=e21]:
          - link "Activity" [ref=e22] [cursor=pointer]:
            - /url: /activity
    - generic [ref=e23]:
      - generic [ref=e24]:
        - text: Priya Shah
        - generic [ref=e25]: · Admin
      - button "Sign out" [ref=e26] [cursor=pointer]
  - main [ref=e31]:
    - generic [ref=e34]:
      - generic [ref=e36]:
        - link "Back to resources" [ref=e37] [cursor=pointer]:
          - /url: /admin/resources
        - heading "Board Room" [level=1] [ref=e43]
        - paragraph [ref=e44]: Room · London office · 12 seats · Times are UK time.
      - region "Details" [ref=e45]:
        - heading "Details" [level=2] [ref=e46]
        - generic [ref=e47]:
          - generic [ref=e48]:
            - generic [ref=e49]:
              - generic [ref=e50]: Name
              - textbox "Name" [ref=e51]: Board Room
            - generic [ref=e52]:
              - generic [ref=e53]: Location
              - textbox "Location" [ref=e54]: London office
            - generic [ref=e55]:
              - generic [ref=e56]: Description
              - textbox "Description" [ref=e57]: L5, 12 seats
          - generic [ref=e58]:
            - generic [ref=e59]:
              - generic [ref=e60]: Seats
              - spinbutton "Seats" [ref=e61]: "12"
              - paragraph [ref=e62]: Members can book for up to 12 people
            - group "Features" [ref=e63]:
              - paragraph [ref=e64]: Features
              - generic [ref=e65]:
                - generic [ref=e66] [cursor=pointer]:
                  - checkbox "Screen" [checked] [ref=e68]
                  - generic [ref=e69]: Screen
                - generic [ref=e70] [cursor=pointer]:
                  - checkbox "Video conference" [checked] [ref=e72]
                  - generic [ref=e73]: Video conference
                - generic [ref=e74] [cursor=pointer]:
                  - checkbox "Whiteboard" [checked] [ref=e76]
                  - generic [ref=e77]: Whiteboard
          - generic [ref=e78]:
            - button "Save resource" [ref=e79] [cursor=pointer]
            - button "Retire Board Room" [ref=e80] [cursor=pointer]
      - region "Block Board Room for maintenance" [ref=e81]:
        - heading "Block Board Room for maintenance" [level=2] [ref=e82]
        - generic [ref=e83]:
          - paragraph [ref=e84]: Bookings the block clashes with are listed first. Nothing is cancelled until you confirm; then they are cancelled with your reason.
          - generic [ref=e86]:
            - generic [ref=e87]:
              - generic [ref=e88]: From date
              - generic [ref=e89]:
                - textbox "From date" [ref=e90]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e91] [cursor=pointer]
            - generic [ref=e95]:
              - generic [ref=e96]: From time
              - combobox "From time" [ref=e98]
            - generic [ref=e99]:
              - generic [ref=e100]: To date
              - generic [ref=e101]:
                - textbox "To date" [ref=e102]:
                  - /placeholder: dd/mm/yyyy
                - button "Choose date" [ref=e103] [cursor=pointer]
            - generic [ref=e107]:
              - generic [ref=e108]: To time
              - combobox "To time" [ref=e110]
          - generic [ref=e112]:
            - generic [ref=e113]: Reason (required)
            - textbox "Reason (required)" [ref=e114]
          - button "Block Board Room" [ref=e116] [cursor=pointer]
```