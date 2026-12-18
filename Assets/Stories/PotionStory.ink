VAR firstMeet = true
VAR beforeMinigame = true
VAR haveMinigameReq = false
VAR sexCount = 0

{
    - isIntro:
        -> Intro
    - else:
        -> Deny
}

=== Intro ===
...
* [Hello, my name is Enchanting Charm, I'm new around here!]
I'm Remedy, that gem on your body... I'm watching you

=== Deny ===
No, I'm good

-> END