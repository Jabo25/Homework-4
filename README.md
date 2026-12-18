# Homework-4

Sami Lawrence - Added script called HeroMove.cs that uses the A* algorithm. Supposedly, it should allow
the hero move to a specific with a mouse click as per the instructions. Just add it to the hero GameObject
and using the other codes that were implemented, it should work. It should also work by not moving the hero
if the area is inaccessible.


Joshua Jacobs -- I added a script called grid.cs, path node.cs, and the initialization function inside of pathfinder.cs

How do the functions work? 
Basically, my grid.cs object I made gots through the hierarchy of the list and then has a for each loop in it. the foreach loop goes through every box on the maze grid. white boxes are all safe to walk on, so white boxes are marked as safe. I use transform.position to check the location of the box. I use the location of the box as an index on a 2d array which allows me to make a node object and key them by the x and z values. This makes it possible for the user to look right and left in the adjacency list and use that to check if it is a safe grid box to go to. The node stores h(x) and g(x) in it and has everything needed to be able to do a* search. 
