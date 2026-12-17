VAR has_poney = 0
VAR isIntro = true

{
    - isIntro:
        -> Intro
    - has_poney == 1:
        -> EatPoney1
    - else:
        -> NothingNew
}

=== EatPoney1 ===
Such a charming submissive poney you're bringing me here, what is your name my little?
Swift Shot was looking ahead, not reacting the slighest #text narration
- [She is named Swift Shot]
A shiver of pleasure went through Swift Shot body as you said her name #text default
She did a few steps toward Dainty Trance, whom suddenly opened her mouth wide, wider than you could ever expect her to
TODO
-> END

=== Intro ===
Oh my, what a charming-looking poney you are, what is your name, little one
* [Enchanting Charm] -> Intro2

=== Intro2 ===
Enchanting Charm, you are in the presence of Lady Dainty Trance, you may bow your head
Few have heard of me, I am in fact the right owner of this land, long before the elements of harmony even existed
I have been quite... diminished, but of course with a bit of help this won't last, and the one helping me would be diligeantly rewarded
That's a quite pretty cutie mark you have, tell me more about it?
* [I am very good at convincing others] -> Intro3

=== Intro3 ===
Such a precious poney I found, if you were to bring me, let's say 3... no, 2 ponies, I could make myself a few subjects
To help you I shall grant you this gem, it'll amplify your powers using what you have between your legs
Just go back to your village and get close to a few poneys, once you had your way a few times with one of them, they will be more enclined to join you
You will then bring them back to me, now go
-> END

=== NothingNew ===
TODO: sentences depending of progress
-> END