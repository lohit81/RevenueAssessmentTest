Feature: StampDuty

A short summary of the feature

Scenario: Navigate to the stamp duty page
  Given I am on the Service NSW stamp duty calculator page
  When I click the "Check online" button
  Then I should see message "Revenue NSW calculators" on subsequent page	
  #Calculate Stamp duty for a vehicle
  When I select Yes for Is the vehicle used
  And I enter "50000" as the vehicle amount
  And I click "Calculate" button on the stamp duty calculator page
  Then I can see "Motor vehicle registration" label on the pop up window
  And I hit Close button to close the window pop up

