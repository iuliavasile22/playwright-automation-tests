@bdd @login
Feature: Login
  As a registered user of Automation Exercise
  I want to log in with my email and password
  So that I can access my account

  Background:
    Given I am on the Automation Exercise homepage

  @smoke
  Scenario: Successful login with valid credentials
    Given I have a registered account
    When I open the login page
    And I log in with my registered credentials
    Then I should see that I am logged in

  @negative
  Scenario: Login fails with invalid credentials
    When I open the login page
    And I log in with email "wrong_email@gmail.com" and password "wrong_password"
    Then I should see the error "Your email or password is incorrect!"
