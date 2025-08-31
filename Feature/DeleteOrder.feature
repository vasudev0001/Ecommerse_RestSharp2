Feature: DeleteOrder

A short summary of the feature
# create and send request for create order
@tag1 
Scenario Outline: Delete ordered product
	Given Login to the application
	And create a request to add a product
	And add product details with form data
	When send reques to add a product
	And create and send request for create order
	Then Validate the create order response status code <statusCode> and message "<message>" 
	When Create a request for the delete order
	And Send request to delete ordered product
	Then Validate the delete order responce message "<deleteResponceMessage>" and <deleteStatuCode> 
Examples: 

| statusCode | message                   | deleteResponceMessage       | deleteStatuCode |
| 201        | Order Placed Successfully | Orders Deleted Successfully | 200             |
