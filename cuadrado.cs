// La clase cuadrado encapsula el dato primitivo "lado"  
// -> Este comentario explica que esta clase guarda el valor del lado de un cuadrado.

// Se declara una clase pública llamada 'cuadrado'
public class cuadrado
{
    // Se declara el atributo 'lado' como privado para que solo la clase pueda modificarlo directamente
    private double lado; // Este atributo guardará un número decimal que representa la medida del lado

    // Se define el constructor de la clase, el cual recibe un número para inicializar el lado
    public cuadrado(double lado)
    {
        // 'this.lado' se refiere al atributo de la clase y se le asigna el valor recibido en el parámetro
        this.lado = lado;
    }

    // Método público que devuelve el área del cuadrado
    public double area()
    {
        // La fórmula del área de un cuadrado es lado multiplicado por sí mismo
        return lado * lado;
    }

    // Método público que devuelve el perímetro del cuadrado
    public double perimetro()
    {
        // El perímetro de un cuadrado es 4 veces su lado
        return 4 * lado;
    }
}


