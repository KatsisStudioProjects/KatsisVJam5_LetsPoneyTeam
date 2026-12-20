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
You found one? Great, follow me! The lake isn't far from here #text default
You will see it's easy as pie, just aim where you think the fish will jump and throw!
Try to get one, you'll quickly get the hang of it
-> END

=== MinigameIntroRepeat ===
You have one? Great, let's get some more fish!
You know the idea now, try to catch a few
-> END

=== AfterMinigameSex2 ===
As you were still trying to catch a fish, Swift Shot jumped onto you #text narration
I can't wait anymore, put yourself inside me #text default
Not waiting for an answer, she pushed you to the floor and started rubbing herself, spreading her dampness on your body #text narration #cg show #background lake
Her belly was still full from last time, rubbing against your belly as Swift Shot seemed to look at a point far behind you
As soon as your erection started poking her body, Swift Shot climed on it, barely acknowledging it
As she started moving, you could barely see a trace of concience left in her eyes, droll falling from her mouth as she tried to speak incoherently
She continued to move faster and faster, stronger and stronger, never getting enough of it
It didn't take long for her to cum, but she kept moving, seemingly exausted, as if this wasn't her choice anymore
The continued moving her body against yours, driven by the power of the gem
And after some more effort, it finally started lighting up, its heat filling your body
Your mind flashed as you emptied yourself inside her, her belly expanding as she let a cry of pleasure #cg cum
She then fell on you, her eyes seemingly in a daze #cg hide
You waited a few minutes, but she didn't seem willing to move
* [Are you okay? Should we go?]
Her voice was bland, expressionless as she answered
Yes, if you desire so #text default
She slowly standed up, moving her body with difficulty before staring at you #text narration
(She seems totally hypnotized, I should bring her to the forest) #background none
-> END

=== AfterMinigameSex1 ===
You're nearly a pro, now! #text default
I have been expecting this you know, both the fishing... and what come after
As she turned her back on you, she raised her leg, giving you a glimpse of her impatiance #text narration
The walk to the clearing was hasty and as soon as you arrived, Swift Shot was already on you #background lake
I have been so pent up since our last time, you know #text default
She pushed you on the floor, her snout already between your legs #text narration
I have been talking about you to Puff, I'm sure she would also very enjoy spending time with you #text default
Swift Shot started licking your sheath, running her tongue around as you slowly grew inside her mouth #text narration #cg show
Once fully grown, she gave you a satisfying look, before climbing on top on your body
After positionning herself she starred in to your eyes with a grin and pushed herself down
I have been craving this so much #text default
Moans filled the air as Swift Shot was grinding on you, her body rearing up under the pleasure #text narration
You could slowly feel the gem beginning to shine as something was building inside you
Until suddenly, it flashed even brighter than before as you lost all control of yourself
Her eyes turned white as cum filled her insides #cg cum
She felt on your body, panting, her eyes entranced
I feel so full... #text default
She stayed a few minutes laying on you before struggling to stand up, wobbling a bit before speaking #text narration #cg hide
We should go back to the village, I can barely stand #text default
But you will come back right? But also impregnate Puff, fill her like you filled me #background none
-> END

=== AfterMinigameSex0 ===
Nice throw, you did great for your first time! #text default
Let's stop here for now, I want to show you something next
Come on, follow me, it's a small detour but it'll be worth the walk!
You followed her, listening her speaking about everything, walking for awhile before reaching a small clearing #text narration #background lake
Ta-dah! This is usually where I come to have a bit of tranquility, come on, come sit! #text default
She trotted a few meters before laying down on the grass #text narration
This is a great place, nopony knows about it aside from Puff! #text default
As she continued speaking, you couldn't help looking at her legs, slightly spread #text narration
There, Swift Shot's private parts were barely visible, half hidden behind her thigh
You tried to keep yourself from looking, but you could feel your arousal slowly rising within you as she was speaking without a care in the world
But after a few instants you realized that Swift Shot had stopped speaking, a lewd smile on her face, looking at your throbbing boner
Saw something to your liking? #text default
Before you had time to say anything, she was already on you, slowly rubbing herself on you #text narration #cg show
I hope you don't mind me taking the lead #text default
As she said that, she moved your penis toward her entrance, slowly pushing you inside her #text narration
Ngh- You're bigger than Puff- #text default
As you tried to answer, Swift Shot pushed her body against yours, locking both of your tongues #text narration
And as she was exploring every nook and cranny of your mouth, she started moving up and down
First slowly, then with more and more haste and intent and as she was done kissing you, she was back to her full confidence
So, ahn- How is that? Not bad isn't it? #text default
Not giving time for an answer, she started moving even more forcefully, her eyes full of confidence locked into yours #text narration
After a bit her movements became more erratic, her voice more ragged, and as you fell something building inside you, you saw her grinning
Come on, just let it go, fill me up inside! #text default
And as to leave you no choice she began to move even more erratically until your mind flashed as you started feeling the power of the gem, you emptied yourself inside her at the same time #cg cum #text narration
As Swift Shot was cumming, something felt different, as if for a bit she was not really herself
But after a bit, the light in her eyes came back #cg hide
She took a few seconds to recover and then, as it was nothing, stand back on the ground
Phew, that sure was something! We should get back before it get too late #text default
If you find another stick don't hesitate to come back for more fishing, reward included of course!
You cheerfully went back to the village, listening to Swift Shot talking about everything and nothing at all, once there she gave you a little peck and slowly trotted toward her house #text narration #background none
-> END

=== Meet ===
Heya! You're new around here aren't you? #text default
* [I'm from the east, my name is Enchanting Charm, nice to meet you!] -> Meet2

=== Meet2 ===
Nice to meet you too, my name is Swift Shot, if you're looking for someone that know about fishes, I'm your pony!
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
Found any stick yet? #text default
Take your time, I'll be here all day!
-> END