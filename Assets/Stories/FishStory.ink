VAR firstMeet = true
VAR beforeMinigame = true
VAR haveMinigameReq = false
VAR sexCount = 0

{
    - firstMeet:
        -> Meet
    - beforeMinigame:
        -> BeforeMinigame
    - else:
        -> NothingNew
}

=== BeforeMinigame ===
{ haveMinigameReq:
        -> MinigameIntro
    - else:
        -> NothingNew
}

=== MinigameIntro ===
You found one? Great, follow me! The lake isn't far from here
You will see it's easy as pie, just aim where you fish will jump and throw!
Try to get a few ones, you'll quickly get the hang of it
-> END

=== AfterMinigame ===
You did great for your first time! Come on, follow me, I know a great detour before we go back
You followed her a few dozen minutes, listening her speaking non-stop, before reaching a reaching a small clearing #text narration
Ta-dah! #text default
-> END

=== Meet ===
Heya! You're new around here aren't you?
* [I'm from the east, my name is Enchanting Charm, nice to meet you!] -> Meet2

=== Meet2 ===
Nice to meet you too, my name is Swift Shot, if you're looking for someone that know about fishes, I'm your poney!
Oh I know, would you like to come fish with me?
* [Sure why n-] -> Meet3
* [I don't real-] -> Meet3

=== Meet3  ===
Yesyesyes that's a great idea! Okay so we need spears and-
Oh, but I only have one, do you think you could get me a stick?
* [Spears?]
To catch fishes you silly! It would be too sleepery with our hooves
I will start working on the rest, come back here when you have some!
-> END

=== NothingNew ===
Found any stick yet?
Take your time, I'll be here all day!
-> END