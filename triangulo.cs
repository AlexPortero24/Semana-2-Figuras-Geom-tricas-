// La clase triangulo encapsula los datos primitivos base y altura  
// -> Este comentario indica que esta clase guardará la base y la altura del triángulo.

public class triangulo
{
    // Se declara un atributo privado llamado baseT
    // -> Guardará el valor de la base, es privado para protegerlo
    private double baseT;   // base del triángulo

    // Se declara un atributo privado llamado altura
    // -> Guardará la altura del triángulo como número decimal
    private double altura;  // altura del triángulo

    // Se define el constructor que recibe dos valores: baseT y altura
    public triangulo(double baseT, double altura)
    {
        // Se usa 'this' para diferenciar entre el atributo y el parámetro
        // El valor enviado desde afuera se guarda dentro del atributo baseT
        this.baseT = baseT;

        // Se guarda el valor recibido de altura dentro del atributo altura
        this.altura = altura;
    }

    // Método público que calcula el área del triángulo
    public double area()
    {
        // Fórmula del área de un triángulo: (base * altura) / 2
        return (baseT * altura) / 2;
    }

    // Método público que calcula el perímetro
    // En este caso asume que el triángulo es equilátero (los 3 lados son iguales)
    public double perimetro()
    {
        // Como los tres lados son iguales, el perímetro es baseT * 3
        return baseT * 3;
    }
}

