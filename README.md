# Decorator Pattern
The Decorator Pattern is a design pattern that allows behavior to be added to individual objects  without affecting the behavior of other objects from the same class. It is a structural pattern used for extending functionality.

## When to use it?
- When you have things that wrap around logic rather than being part of it:
    - Logging
    - Caching
    - Authentication 
    - Authorization
    - Retry 
    - Circuit breaker
    - Timing 
    - Metrics

- Behavior needs to be toggled at runtime
- You want to follow Open/Closed Principle New feature = new decorator class. Zero changes to existing code.

Ask yourself two questions:
1. Am I wrapping behavior AROUND something?   → Decorator 
2. Am I changing what something fundamentally IS?  → Inheritance 

## My implementation

### Diagram
![Decorator Pattern Diagram](diagram/decorator-pattern.drawio.png)