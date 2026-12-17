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
As you were still trying to catch a fish, Swift Shot jumped onto you #text narration
I can't wait anymore, come inside me already #text default
Not waiting for an answer, she started rubbing herself, spreading herself on you #text narration
-> END

=== AfterMinigameSex1 ===
You're nearly a pro, now!
I have been expecting this you know, both the fishing and what come after
As she turned her back on you, she raised her leg, giving you a glimpse of her impatiance #text narration
The walk to the clearing was hasty and as soon as you arrived, Swift Shot was already on you
I have been so pent up since our last time #text default
As she pushed you on the floor, her snout was already between your legs #text narration
I have been talking about you to Puff you know, I'm sure she would also very enjoy spending time with you #text default
Swift Shot started licking your sheath, running her tongue inside as you slowly grew inside her mouth #text narration #cg show
Once fully grown, she looked at you, satisfied, before climbing on top
After positionning herself she stared in your eyes with a grinned and pushed herself down
Moans filled the clearing as Swift Shot wasn't letting you a moment of respite, her body rearing up under the pleasure
You could slowly feel the gem beginning to shine as something was building inside you
Suddenly, you lost all control of yourself as the gem flashed even brighter than before
As you emptied yourself inside Swift Shot, you could see her eyes turning white as a belly slowly filled with your cum
She felt on your body, panting, her eyes entranced
I am so full, feels so good #text default
She stayed a few minutes laying on you before struggling to stand up #text narration
She wobbled for a bit before speaking
We should go back to the village, I can barely stand #text default
But you will come back right? To fish with me, and then to fill me up even more
-> END

=== AfterMinigameSex0 ===
Nice throw, you did great for your first time!
Let's stop here for now, I want to show you something next
Come on, follow me, it's a small detour but it'll be worth the walk!
You followed her a few dozen minutes, listening her speaking about everything, before reaching a small clearing #text narration
Ta-dah! This is usually where I come to have a bit of tranquility, come on, come sit! #text default
She trotted a few meters before laying down on the grass #text narration
This is a great place, nobody know about it from Puff! #text default
As she continued speaking, you couldn't help looking toward her legs, slightly spreaded #text narration
There, Swift Shot private parts were barely visible, half hidden behind her thigh
You tried to keep yourself from looking, but you could feel your arousal slowly rising within you as she was speaking without a care in the world
But after a few instants you realized that Swift Shot had stop speaking, a lewd smile on her face, looking at your throbbing boner
Saw something at your taste? #text default
Before you had time to say anything, she was already on you, slowly rubbing herself on you #text narration #cg show
I hope you don't mind me taking the lead #text default
And as she said that, she moved your penis toward her entrance, slowly pushing yourself inside her #text narration
Ngh- You're bigger than Puff- #text default
As you tried to answer, Swift Shot pushed her body against yours, locking both of your tongues #text narration
And as she was exploring every nook of your mouth, she started moving up and down
First slowly, then with more and more assurance and as she was done kissing you, she was back to her full confidence
So, ahn- How is that? Not bad isn't it? #text default
Not letting time to answer, she started moving even more forcefully, her eyes full of confidence locked into yours #text narration
After a bit her movements became more erratic, her voice more ragged, and as you felt something building inside you, you saw her grinning
Come on, just let it go, fill my inside! #text default
And as to let you no choice she began to move even more violently until your mind flashed as you started feeling the power of the gem, you emptied yourself inside her at the same time #text narration
As Swift Shot was cumming, something felt different, as if for a bit she was not really herself
But after a bit, the light in her eyes came back #cg hide
She took a few seconds to recover and then, as it was nothing, stand back on the ground
Phew, that sure was something! We should get back before it get too late #text default
If you find another stick don't hesitate to come back for more fishing, reward included of course!
You cheerfully went back to the village, listening to Swift Shot speaking about all and nothing, once there she gave you a little peck and slowly trotted toward her house #text narration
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