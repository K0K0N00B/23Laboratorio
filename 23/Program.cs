using _21;

PizzeriaLoca miPizzeria = new PizzeriaLoca();


miPizzeria.OrderPizza();


string[] pedido = { "Peperoni", "Nutella" };
miPizzeria.OrderPizza(pedido);


miPizzeria.OrderPizza(true);