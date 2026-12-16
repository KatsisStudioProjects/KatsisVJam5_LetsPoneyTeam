VAR firstMeet = true
VAR beforeMinigame = true
VAR haveMinigameReq = false
VAR sexCount = 0

{
    - firstMeet:
        -> Meet
    - beforeMinigame && haveMinigameReq:
        -> MinigameIntro
    - beforeMinigame && not haveMinigameReq:
        -> NothingNew
    - sexCount == 0:
        -> AfterMinigameSex0
    - sexCount == 1:
        -> AfterMinigameSex1
    - else:
        -> AfterMinigameSex2
}

=== MinigameIntro ===
{ - sexCount == 0:
        -> MinigameIntroFirst
    - else:
        -> MinigameIntroRepeat
}

=== MinigameIntroFirst ===
You found one? Great, follow me! The lake isn't far from here
You will see it's easy as pie, just aim where you fish will jump and throw!
Try to get one, you'll quickly get the hang of it
-> END

=== MinigameIntroRepeat ===
You have one? Great, let's get some more fish!
You know the idea now, try to catch a few
-> END

=== AfterMinigameSex2 ===
-> END

=== AfterMinigameSex1 ===
-> END

=== AfterMinigameSex0 ===
Nice throw, you did great for your first time!
Let's stop here for now, I want to show you something next
Come on, follow me, it's a small detour but it'll be worth the walk!
You followed her a few dozen minutes, listening her speaking non-stop, before reaching a reaching a small clearing #text narration
Ta-dah! This is usually where I come to have a bit of tranquility, come on, come sit! #text default
She trotted a few meters before laying down on the grass #text narration
This is a great place, nobody know it apart from Puff Nut! #text default
As she continued speaking, her legs spread, you couldn't help yourself from throwing a look between them #text narration
There, Swift Shot private parts were barely visible, half hidden between her thigh
You tried to keep yourself from looking, but could feel your arousal slowly growing within you as she was continuying to speak without a care in the world
But after a few instants you realized that Swift Shot had stop speaking, a lewd smile on her face, looking at your throbbing boner
Before you had time to say anything, she was already on you
Found something at your taste? #text default
Swift Shot was locking her eyes into yours while slowly rubbing herself against yourself #text narration #cg show
Let me take the lead #text default
As she said that, she placed herself on her you are started pushing yourself inside her #text narration
Ngh- You're bigger than Puff- #text default
As you started speaking, Swift Shot pushed her body against her, locking her tongue with yours #text narration
And as she was exploring every nook of your mouth, she started moving up and down
She continue moving, with more and more assurance and as she was done kissing you, she was back to her full confidence
So, ahn- How is that? #text default
Not letting time to answer, she started moving even more forcefully, never removing her eyes from yours #text narration
After a bit her rhythm became more erratic, her voice more ragged, and as you felt yourself building inside you, you saw her grinning at you
Come on, I feel you getting close, fill my inside! #text default
And as to let you no choice she began to move even more violently until your mind flashed, you started feeling the power of the gem as you emptied yourself inside her #text narration
As Swift Shot was cumming, something felt different, as if for a bit she was not really herself for a bit
But after a bit, the light in her eyes came back #cg hide
Phew, that sure was something! We should get back before it get too late #text default
If you find another stick don't hesitate to come back for more fishing, reward included of course!
You joyfully went back to the village, listening to Swift Shot speaking about all and nothing, once there she gave you a little peck and slowly trotted toward her house #text narration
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