•	“The system must send the customer an automated welcome email containing their portal login credentials upon first registration”
o	When they say registration, do they mean the approval by Mr. Marais or what because the customer can only log in not register.
o	This will be when Mr. Marais adds the customer to the system, after he accepts the booking request. 
•	“update any customer’s contact details at any time.”
o	Does this mean that this can be extended or it has to be included (meaning that even though Mr. Marais can update at any time but the update is still a must?) 
•	“Each engine in the registry must be linked to a specific customer.”
o	In the use case diagram how do we show that link.
o	I think we can only show that in the class diagrams. A use case model only shows “Who does What”, so showing that Mr. Marais registers an engine is enough, you don’t have to show whose name he registers that engine under. 
•	“The system must support the transfer of an engine from one customer to another (e.g., when an engine is sold), while retaining full historical service records.”
o	So how do they sell to one another? Is a customer able to see or view other customers? Do they use the portal to view other customers? How do they get the contacts of one another in order for a sale to occur? Or Mr. Marais is the one who deals with the sales?
o	Don’t pay attention to that, just change ownership of the engine
•	“Create a new service request, linking it to a specific customer and engine.”
o	The link question
•	“capture service notes and findings against each service request at any stage.”
o	Extend or include question

	So in terms of payment, do the customers pay in the portal or they have to go to the workshop and make the payment there?
	I think such information was left out so we can create our own scenario and add unique use cases
	



-	I think “search engine registry” and “Register engine” should be separate use cases. By using the “include”, this implies that every time Mr. Marais searches for an engine, he must register that engine which is not always correct because what if that engine already exists in the system.




Questions

-	Clarification on extends and includes
-	Does the preview invoice have to be associated with a service request
o	Preview and finalise invoice can come from generate invoice and lets make it an include
-	Are we allowed to create our own users?
-	What if we were to accommodate for the logistics, say maybe after Mr Marais has approved your service request, and then when the engine is being shipped to the workshop for repairing, a tracking system for it can be made, so that the customer will know that their engine arrived at Mr Marais as Mr Marais also has International customers, too those who can’t take the engine to the workshop on their own. OK, I THINK THIS IS OUT OF THE 3RD YEAR PROJECT SCOPE.
o	Didn’t ask

-	So, the system that we’re creating is it the website where the customers get the form to fill, or are we creating the portal for customers? Basically, my question is, we have to create 3 things, which is the publicly accessible website for the workshop, the system used by Mr Marais, and the customer self-service portal?
o	Log in as customer and log in as owner
-	What if in the customer self-service portal, we could include a thingie for rewards, more of a loyalty program, and all that with discounts and stuff.
-	So, when it comes to the customer sending engines for a service request, is there any limit to how many customers can be serviced in a specified period?
o	Don’t cater for that
-	In the selling of an engine, does Mr Marais act as an intermediary between the 2 clients and then get his share for making the sale possible, and are customers the ones who make the sale, or is Mr Marais the one responsible? Can’t we just make this feature available in the self-service portal?
o	Just make it transfer ownership

-	Can’t we do the digital money thing to make the client pay as they receive the invoice? Either make this available on the self-service portal.
o	This is too much work. So just do the one below
o	Customer can make a payment on their own or the owner 
-	The system can also send reminders to the clients if their invoices are still not paid, maybe after a week or 3 days.
o	From Time add a use case of send payment remainder
-	What if Mr Maraius can have a person who can manage consultations for the engine, or he could handle consultations himself. There are clients who just wish to consult about an engine or maybe have someone check it out before having to fix it. This can also be part of a service or something.
o	This will create a lot of use cases so do not consider.
New Questions
-	What if Mr Marai were to only sell the parts. Say maybe a customer just wants the part. They don’t want the service for instance when the customer is a mechanic themselves. Why can’t we sell the parts to them?
-	What if when we are managing parts we also accommodate for ordering the parts. Maybe wen make a form on the systems for Mr Marais to fill and submit to supplier?
-	What if in the app we can have a forum or maybe where the boat community can also communicate with each other. Here maybe Mr Marai can also be able to pass out maybe discounts or maybe new things happening in his workshop. Say maybe he is taking a vacation. He can post here and then all his customers will know.
o	Pausing/Paused (Read-only): In many platforms (like Facebook Community Chats), this means users can still read previous messages but cannot send new ones.
o	Locking/Locked: The chat or thread is restricted so that members cannot post, usually done to stop an argument or spam.
o	Disabling/Closing the chat function: The admin disables the ability for members to chat, often due to violations of community standards, spam, or abuse.
o	"Admin Only" Mode: Some platforms allow admins to configure the chat so only they can post, commonly used for announcements, sometimes known as enabling "admin mode".
o	Removing/Deleting the chat: The admin permanently removes the chat functionality. 
-	Used this for service docket: https://safetyculture.com/library/construction/the-service-docket
-	On Service Note, the guideline is what the customer can do to avoid the problem next time, satisfactory is whether the customer was satisfied with the service or not.
-	https://mockflow.com/signup?inviteid=f1ohdekt
-	https://www.figma.com/team_invite/redeem/fHQB6YugMzoJImTCeG6q2M?t=1jwflvrGB7J4nCEX-22
-	



Meeting
•	Make Mr Marai an Owner
•	Update and view can be an extend from search
•	In Time say ‘Flag inactive customers’
•	Include from adding customer to Register engine [Assumption]
•	Extend from Searching engine to viewing service history
•	Don’t pay attention to that, just change ownership of the engine
•	Display dashboard is how you’ll give the view to the owner
•	Change use case to ‘Manage Service’
•	Link ‘records parts used’ using extend with manage service
•	When you record parts there should be a reduce in the parts. So extend reduce parts from record parts used.
•	Extend generate invoice from update service request
•	Add a manage invoice use case and then extend with Preview invoice, exporting invoice and capture payments and view outstanding invoice.
•	Under update service request, extend a send completion notification
•	Make the customer register itself. Reuse the add new customer from owner. 
•	If customer registers themselves (Assume) all the usernames will be email addresses and when the owner registers the customer himself then you could have ‘generate registration confirmation’ so as they’ll have that as a reference, This is an include.
•	Generate registration confirmation is also a welcome email.
•	You can assume that once a customer registers they can submit a booking request.
•	“If accepted, the system must automatically create a customer record (if the customer does not already exist)” We assume the customer is already registered.
•	To submit a booking request you must be registered. Remove the ‘Website accessing freely thing’
•	Extend going to view service history.
•	1 person on Customer and Time
•	Another on manage service
•	Manage customer and search engine registry, plus the transfer of ownership can be another person
•	Manage invoice, manage pars and



 
 
Meeting 2nd
•	Capture if its accepted or rejected as an attribute.
•	ServiceRequest and Service as 1 to 1.
•	Part is linked with ServiceDocket not with Service.
•	Question Boitumelo: Owner can generate the invoice or they can retrieve it from a list of invoices from being stored.
•	Assume VAT % will not change.
•	Notification bells. Customer can have 0 to many notifications and then that notifications for a customer.
•	A payment attribute for the invoice table
•	Make it an assumption to send payment remainder. Say 30 days.
•	Ordering parts is too much.
•	Service can have 0 or many notes, which is a date and a description
•	Selecting a customer and the engine and then these could start.
•	Service docket id. Selecting is the one that saves and when you close docket invoice is generated.
•	Status update could be 
•	|| Update service docket and then link with capture service notes and the record parts and material used.
•	Capture hours and notes
•	Service history is your worklog. So no longer need Service history.
•	For part payment there’ll be payment
•	Assumption: username is an email address
•	Grouping labour cost, parts used, sub total for parts and labour costs.
•	Taking out transfer engine. Take off selling parts.
•	Leave only manage part and it deals with adding a part changing quantity, add, update, or delete in one.
•	Invoices group them into parts and labour costs.
