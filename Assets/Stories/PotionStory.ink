VAR firstMeet = true
VAR beforeMinigame = true
VAR haveMinigameReq = false
VAR sexCount = 0

{
    - firstMeet:
        -> Intro
    - else:
        -> Deny
}

=== Intro ===
... #text default
* [Hello, my name is Enchanting Charm, I'm new around here!]
    -> Intro2

=== Intro2 ===
I'm Remedy, that gem on your body... I'm watching you
-> END

=== Deny ===
No, I'm good #text default
-> END