VAR firstMeet = true
VAR beforeMinigame = true
VAR haveMinigameReq = false
VAR sexCount = 0

{
    - firstMeet:
        -> Meet
    - haveMinigameReq:
        -> Sex
    - else:
        -> NothingNew
}

=== Meet ===
Hm? What'you're looking at?
* [I'm new around here, my name is Enchanting Charm!] -> Meet2

=== Meet2 ===
Ah yeah, I'm Puff Nut, now scram
* [Can I help you with anything? Maybe we could make better acquaintance] -> Meet3

=== Meet3  ===
Okay listen... I don't usually do that but you're pretty cute
So do me a favor, Swift Shot had been on my back these days
I have been throwing my cigarettes butts around and she hate that, she hate me smoking actually
Help me clean around and I'll give you a reward okay?
-> END

=== Sex ===
-> END

=== NothingNew ===
Let me finish my smoke, should let you plenty of time to finish cleaning
-> END