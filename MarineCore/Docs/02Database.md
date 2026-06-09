## Storing our DB in SQL Scripts

Will add some more guidelines after our discussion.

1. Schema - This is where the initial structure of our database will live(The current one)
2. Migrations - Here's where all our changes go. The plan is not to touch the Schema folder once we've created our initial structure. Things like "Altering" the tables, 
adding new tables "later", and other changes will live here.
3. Seed - This is where our (Testing) data lives. e.g, after creating the Customer table, the script to add customers (INSERT) would live here.
