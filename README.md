# apbd-cw2-git-s32909
## Description
A rental system for a school, supports adding students and teachers as users and 3 different types of equipment and allows managing rentals.
## Design
The whole interaction with the user happens in Program.cs. Commands are input and tokenized by the GetCommand() method from the InputHandler class.
There is also a ConsoleUi class, this one contains a few methods widely used across the program to follow the DRY principle.
<br>
The user interacts with the "database" through DataController and RentalController, which will be mentioned later.
### Users
Students and teachers are represented by the same User class which has a Type field to differinciate one from another.
It was done this way and not using inheritance from another User class because, according to the task, there are no significant differences between teachers and students which would require it.
### Equipment
Equipment, however, is ought to have different additional fields depending on the type of it, so there are 3 classes that extend the main Equipment one.
### Repositories and Controllers
Every Repository(Users, Equipment, Rentals) is an interface, because we actually don't really want to depend on the Repository classes themselves.
Such approach allows us to decouple Controllers and Repos.
<br>
While Repos and Contrs both have methods with similiar names, Controllers handle logic like following the rules for renting and finding correct Users and Equipment from the data entered by the user,
whereas Repositories just execute the method the Controller asked for without checking much.
### Why two controllers
Because otherwise we would have a "God Entity" that does everything, so I decided to divide it into DataController which gives access to the data inside UserRepo and EquipRepo, and RentalController which allows to manipulate rentals.
### Why LinkedLists
Because most of the time we gon't really need to access something by index and adding and removing elements from linkedlists is faster than it is from arrays.

## How to run
Run Program.cs

## P.S. 
There were multiple working branches which were later merged into main or merged into one another and then to main, but for some reason they weren't pushed to GitHub.
