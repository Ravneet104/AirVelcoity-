using SplashKitSDK;
using static SplashKitSDK.SplashKit;

// Creating constant and varibales 

const double High_Efficient_Strouhal = 0.2;
const double Low_Efficient_Strouhal = 0.4;
const int A_frequency = 15;
const int E_frequency = 14;
const int A_Amplitude = 21;
const int E_Amplitude = 22;

double maxSpeed, minSpeed;

// Programe Details 
WriteLine("Hi there, this programe will tell you the max. and min. speed of American and European Swallow");

// for American Swallow  
maxSpeed = (double)A_frequency * (double)A_Amplitude / High_Efficient_Strouhal;
minSpeed = (double)A_frequency * (double)A_Amplitude / Low_Efficient_Strouhal;
WriteLine();
WriteLine($"Max Speed of American Swallow is {maxSpeed}");
WriteLine($"Min Speed of American Swallow is {minSpeed}");

// for European Swallow 
maxSpeed = (double)E_frequency * (double)E_Amplitude / High_Efficient_Strouhal;
minSpeed = (double)E_frequency * (double)E_Amplitude / Low_Efficient_Strouhal;
WriteLine();
WriteLine($"Max Speed of European Swallow is {maxSpeed}");
WriteLine($"Min Speed of European Swallow is {minSpeed}");

// made by Ravneet Singh. 