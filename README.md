# Contexto:

## **Introducción**

El **sistema de ejecución de tareas** de SwiftCollab ocasionalmente **falla al procesar las tareas correctamente**, causando **un comportamiento inesperado e ineficiencias**. Los ingenieros han identificado que el **código existente contiene errores lógicos y carece de un manejo adecuado de errores**, lo que lleva a **ejecuciones fallidas y un rendimiento inconsistente**.

Su tarea es utilizar un LLM para **depurar el código, identificar ineficiencias y mejorar el manejo de excepciones**, asegurando que el sistema sea estable y se ejecute eficientemente.

## **Instrucciones**

### **Paso 1: Revisar el Escenario**

El sistema de ejecución de tareas de SwiftCollab procesa solicitudes de usuarios en tiempo real. Sin embargo, algunas tareas fallan debido a **errores no gestionados y a una gestión ineficiente de las tareas**, lo que provoca interrupciones en el sistema.

* **Problema:** Los errores y la mala gestión de excepciones provocan fallos en las tareas y lentitud en el procesamiento.  
* **Objetivo:** Utilizar un **LLM para detectar y corregir errores, mejorar la gestión de excepciones y garantizar que el procesamiento de tareas se mantiene estable**.

### **Paso 2: Analizar el código proporcionado**

A continuación se muestra la **implementación actual de un método de ejecución de tareas**, que contiene **errores ocultos e ineficiencias**.

public class Node  
{  
    public int Value;  
    public Node Left, Right;  
    public Node(int value)  
    {  
        Value \= value;  
        Left \= Right \= null;  
    }  
}  
public class BinaryTree  
{  
    public Node Root;  
    public void Insert(int value)  
    {  
        if (Root \== null)  
            Root \= new Node(value);  
        else  
            InsertRecursive(Root, value);  
    }  
    private void InsertRecursive(Node current, int value)  
    {  
        if (value \< current.Value)  
        {  
            if (current.Left \== null)  
                current.Left \= new Node(value);  
            else  
                InsertRecursive(current.Left, value);  
        }  
        else  
        {  
            if (current.Right \== null)  
                current.Right \= new Node(value);  
            else  
                InsertRecursive(current.Right, value);  
        }  
    }  
    public void PrintInOrder(Node node)  
    {  
        if (node \== null) return;  
        PrintInOrder(node.Left);  
        Console.Write(node.Value \+ " ");  
        PrintInOrder(node.Right);  
    }  
}

### **Paso 3: Utilizar el LLM para depurar y optimizar el código**

1. **Solicite a un LLM (por ejemplo, Microsoft Copilot** ) que analice el código de ejecución de tareas proporcionado e identifique posibles problemas.  
2. **Solicite optimizaciones** para:  
   * Implementar un **manejo de excepciones** adecuado para evitar bloqueos cuando fallen las tareas.  
   * Añadir **comprobaciones de nulos** para garantizar que el programa no se interrumpe con una entrada no válida.  
   * Introducir **el registro** para rastrear errores en lugar de sólo imprimir mensajes.  
   * Sugerir **una lógica de reintento simple** para tareas fallidas sin requerir concurrencia compleja.  
3. **Revisar y evaluar** las **sugerencias** del LLM, asegurándose de que son **realistas dado el nivel de habilidad de los alumnos**.  
4. **Refactorizar el código**, incorporando **mejoras válidas generadas por la IA**.

### **Paso 4: Envía tu trabajo**

Resultados:

* **Implementación optimizada de la ejecución de tareas** con mejoras impulsadas por el LLM.  
* **Comentarios de código anotados** explicando:  
  * Las modificaciones generadas por LLM.  
  * Por qué cada cambio mejora la gestión de errores y el rendimiento.  
* **Reflexión:**  
  * ¿Cómo ayudó el LLM a depurar y optimizar el código?  
  * ¿Alguna sugerencia generada por el LLM fue inexacta o innecesaria?  
  * ¿Cuáles fueron las mejoras más impactantes que implementaste?

## **Introducción**

El panel de informes de SwiftCollab genera grandes conjuntos de datos que requieren una ordenación eficiente para la recuperación de datos en tiempo real. Actualmente, el algoritmo de ordenación utilizado para organizar informes y análisis es ineficaz, lo que provoca retrasos al procesar grandes cargas de trabajo.

Para mejorar el rendimiento, el equipo de ingeniería quiere evaluar y optimizar el algoritmo de ordenación utilizado en su sistema.

Tu tarea es utilizar un LLM para analizar, optimizar y refactorizar el algoritmo de ordenación, asegurando un procesamiento de datos más rápido y eficiente.

## **Instrucciones de la Actividad**

### **Paso 1: Revisar el Escenario**

El sistema de SwiftCollab necesita ordenar grandes conjuntos de datos de forma eficiente para realizar análisis e informes. La implementación actual se basa en un método de ordenación simple, pero no es escalable para grandes volúmenes de datos.

Problema: El algoritmo de ordenación utilizado para los informes de datos no está optimizado, lo que provoca tiempos de procesamiento lentos.Objetivo: Utilizará un LLM para evaluar el algoritmo de ordenación actual, determinar su complejidad y refactorizarlo para mejorar su eficiencia.

### **Paso 2: Analizar el Algoritmo de Ordenación Proporcionado**

A continuación se muestra la implementación actual de un algoritmo de ordenación utilizado para procesar informes.

using System;

public class Sorting

{

    public static void BubbleSort(int\[\] arr)

    {

        for (int i \= 0; i \< arr.Length \- 1; i++)

        {

            for (int j \= 0; j \< arr.Length \- i \- 1; j++)

            {

                if (arr\[j\] \> arr\[j \+ 1\])

                {

                    int temp \= arr\[j\];

                    arr\[j\] \= arr\[j \+ 1\];

                    arr\[j \+ 1\] \= temp;

                }

            }

        }

    }

    public static void PrintArray(int\[\] arr)

    {

        foreach (var item in arr)

        {

            Console.Write(item \+ " ");

        }

        Console.WriteLine();

    }

    public static void Main()

    {

        int\[\] dataset \= { 50, 20, 40, 10, 30 };

        Console.WriteLine("Before Sorting:");

        PrintArray(dataset);

        BubbleSort(dataset);

        Console.WriteLine("After Sorting:");

        PrintArray(dataset);

    }

}

### **Paso 3: Utilizar el LLM para Optimizar el Algoritmo**

1. Solicite a un LLM (por ejemplo, Microsoft Copilot) que analice el algoritmo de ordenación proporcionado e identifique las ineficiencias.  
2. Solicite optimizaciones para:  
   * Sustituir Bubble Sort por un algoritmo de ordenación más eficiente, como Quick Sort o Merge Sort.  
   * Reducir la complejidad temporal de O(n²) a O(n log n).  
   * Optimizar la complejidad espacial utilizando un método de ordenación in situ, si procede.  
   * Soportar la ordenación paralela para mejorar el rendimiento en grandes conjuntos de datos.  
3. Revisar y evaluar las sugerencias del LLM, asegurándose de que proporcionan mejoras de eficiencia significativas.  
4. Refactorizar el código, incorporando las mejoras válidas generadas por la IA.

### **Paso 4: Envíe su trabajo**

Resultados:

* Implementación optimizada del algoritmo de ordenación con mejoras impulsadas por el LLM.  
* Comentarios de código anotados explicando:  
  * Las modificaciones generadas por LLM.  
  * Por qué cada cambio mejora la eficiencia.  
* Reflexión:  
  * ¿Cómo ayudó el LLM a refinar el algoritmo?  
  * ¿Alguna de las sugerencias generadas por el LLM era inexacta o innecesaria?  
  * ¿Cuáles fueron las mejoras más impactantes que implementó?

## **Introducción**

El **motor de automatización del flujo de trabajo** de SwiftCollab es responsable de **priorizar y procesar las solicitudes de API** de manera eficiente. Actualmente, las solicitudes de API entrantes se **procesan secuencialmente**, lo que provoca **retrasos cuando hay mucho tráfico**.

Para gestionar primero las tareas de alta prioridad, el equipo de ingeniería implementó un **sistema de programación basado en colas de prioridad**. Sin embargo, han surgido **cuellos de botella en el rendimiento**, especialmente cuando el sistema gestiona **grandes volúmenes de solicitudes**.

Su tarea consiste en **utilizar un LLM para analizar, optimizar y refinar la implementación de la cola de prioridad**, garantizando **una gestión más rápida de las solicitudes de la API y la escalabilidad del sistema**.

## **Instrucciones**

### **Paso 1: Revisar el escenario**

El sistema de SwiftCollab **pone en cola las solicitudes de API en función de la prioridad**, garantizando que **las solicitudes críticas (p. ej., autenticación, comprobaciones de estado del sistema)** se procesen en primer lugar.

* **Problema:** La **implementación** actual **de la cola de prioridad** **no** está **optimizada**, lo que provoca **largos tiempos de procesamiento** cuando se manejan grandes cargas de trabajo.  
* **Objetivo:** **Utilizará un LLM para refinar la cola de prioridad**, asegurando **una ejecución más rápida y una mejor gestión de los recursos**.

### **Paso 2: Analizar la Implementación de la Cola de Prioridad Proporcionada**

A continuación se muestra la **implementación actual en C\# de la cola de prioridad**, que **procesa las solicitudes de la API** en función de la prioridad asignada.

using System;  
using System.Collections.Generic;  
public class ApiRequest  
{  
    public string Endpoint { get; set; }  
    public int Priority { get; set; }  
    public ApiRequest(string endpoint, int priority)  
    {  
        Endpoint \= endpoint;  
        Priority \= priority;  
    }  
}  
public class ApiRequestQueue  
{  
    private List\<ApiRequest\> requests \= new List\<ApiRequest\>();  
    public void Enqueue(ApiRequest request)  
    {  
        requests.Add(request);  
        requests.Sort((a, b) \=\> a.Priority.CompareTo(b.Priority)); // Inefficient sorting  
    }  
    public ApiRequest Dequeue()  
    {  
        if (requests.Count \== 0\)  
            return null;  
        ApiRequest nextRequest \= requests\[0\];  
        requests.RemoveAt(0);  
        return nextRequest;  
    }  
}  
class Program  
{  
    static void Main()  
    {  
        ApiRequestQueue queue \= new ApiRequestQueue();  
        queue.Enqueue(new ApiRequest("/auth", 1));  
        queue.Enqueue(new ApiRequest("/data", 3));  
        queue.Enqueue(new ApiRequest("/healthcheck", 2));  
        Console.WriteLine($"Processing: {queue.Dequeue()?.Endpoint}");  
    }  
}

### **Paso 4: Utilizar el LLM para optimizar el algoritmo**

1. **Solicite a un LLM (por ejemplo, Microsoft Copilot** ) que **analice** la implementación de la cola de prioridad proporcionada y **sugiera mejoras.**

Solicite **optimizaciones** para:

\- **Sustituir List.Sort() por una implementación Min-Heap (Binary Heap Implementation)** para mejorar la eficiencia.   
**\- Reducir la complejidad de inserción de O(n log n) a O(log n)** utilizando un **montón** binario.  
\- **Refactorización de la operación Dequeue para que se ejecute en O(log n) en lugar de O(n)**.  
\- **Añadir soporte de procesamiento masivo (batch enqueue).**

2. **\- Implementación de un manejo de peticiones seguro para el procesamiento concurrente**.  
3. **Revisar y evaluar** las **sugerencias** del LLM, asegurándose de que son **válidas, eficientes y mantenibles**.  
4. **Refactoriza el código**, incorporando **mejoras válidas generadas por la IA**.

### **Paso 5: Envíe su trabajo**

**Entregables:**

✔ **Implementación optimizada de la cola prioritaria** con **mejoras impulsadas por el** LLM.

**comentarios de código anotados** explicando:

* Modificaciones generadas por LLM.  
* Por qué cada cambio mejora la eficiencia.

**reflexión:**

* ¿Cómo ayudó el LLM a refinar el algoritmo?  
* ¿Alguna sugerencia generada por el LLM fue inexacta o innecesaria?  
* ¿Cuáles fueron las mejoras más impactantes que implementaste?

## **Introducción**

SwiftCollab, una **plataforma de colaboración y automatización de flujos de trabajo** en crecimiento, ayuda a los equipos a gestionar tareas y proyectos. A medida que la plataforma escala, el **sistema de asignación de tareas** ha experimentado **un rendimiento lento**, lo que dificulta la recuperación y asignación de tareas de manera eficiente.

El equipo de ingeniería ha identificado que la **estructura de datos de árbol binario** utilizada para la **priorización de tareas** es **ineficiente** y necesita optimización. Se le ha asignado la tarea de **analizar y perfeccionar la implementación del árbol binario**, garantizando **una recuperación y un procesamiento más rápidos de las tareas**.

Para ayudar en esta optimización, **utilizarás un LLM** para sugerir mejoras, asegurando que el **código es eficiente, escalable y cumple con las expectativas de rendimiento**.

## **Instrucciones de la Actividad**

### **Paso 1: Revisar el Escenario**

El **sistema de asignación de tareas** de SwiftCollab se basa en una **estructura de árbol binario** para almacenar y recuperar tareas basadas en la prioridad. Sin embargo, la implementación actual **no** está **optimizada**, lo que provoca **una recuperación de tareas más lenta** a medida que el sistema se amplía. La estructura existente **carece de un método de búsqueda eficiente** y no garantiza un **árbol equilibrado**, lo que puede degradar el rendimiento con el tiempo.

Su tarea consiste en **refinar la implementación del árbol binario utilizando conocimientos asistidos por LLM**. El objetivo es mejorar su **eficiencia, añadir las funcionalidades necesarias y garantizar que se adapte eficazmente** al crecimiento de la plataforma.

### **Paso 2: Analizar la implementación de árbol binario proporcionada**

El sistema de SwiftCollab utiliza la implementación actual del árbol binario. Revise el siguiente código e identifique áreas de mejora.

La actual implementación de árbol binario se utiliza en el sistema de SwiftCollab. Revise el siguiente código e identifique áreas de mejora.

public class Node

{

    public int Value;

    public Node Left, Right;

    public Node(int value)

    {

        Value \= value;

        Left \= Right \= null;

    }

}

public class BinaryTree

{

    public Node Root;

    public void Insert(int value)

    {

        if (Root \== null)

            Root \= new Node(value);

        else

            InsertRecursive(Root, value);

    }

    private void InsertRecursive(Node current, int value)

    {

        if (value \< current.Value)

        {

            if (current.Left \== null)

                current.Left \= new Node(value);

            else

                InsertRecursive(current.Left, value);

        }

        else

        {

            if (current.Right \== null)

                current.Right \= new Node(value);

            else

                InsertRecursive(current.Right, value);

        }

    }

    public void PrintInOrder(Node node)

    {

        if (node \== null) return;

        PrintInOrder(node.Left);

        Console.Write(node.Value \+ " ");

        PrintInOrder(node.Right);

    }

}

### **Paso 3: Optimizar el código con la ayuda del LLM**

Utilice un LLM para analizar el código proporcionado y recomendar optimizaciones. Las siguientes áreas deben ser abordadas:

* **Equilibrio del Árbol:** Asegúrese de que las inserciones no conducen a un árbol desequilibrado, que puede degradar el rendimiento de la búsqueda.  
* **Funcionalidad de búsqueda:** Implementar un método de búsqueda eficiente para recuperar tareas basadas en la prioridad.  
* **Optimización recursiva:** Reducir las llamadas recursivas redundantes para mejorar la eficiencia.  
* **Mejoras de memoria y rendimiento:** Identificar y aplicar mejoras para optimizar el uso de memoria y el tiempo de ejecución.

Tras revisar las sugerencias del LLM, perfeccione la implementación del árbol binario y asegúrese de que cumple las expectativas de rendimiento.

### **Paso 4: Envíe su trabajo**

Envíe lo siguiente:

* **Código de árbol binario optimizado:** Incluya la implementación mejorada con todos los cambios aplicados.  
* **Comentarios anotados del código:** Documente las mejoras generadas por LLM, explicando el propósito de cada cambio.  
* **Reflexión:** Escriba un breve resumen respondiendo a las siguientes preguntas:  
  * ¿Cómo ayudó el LLM a refinar el código?  
  * ¿Alguna sugerencia generada por el LLM fue inexacta o innecesaria?  
  * ¿Cuáles fueron las mejoras más impactantes que implementaste?

