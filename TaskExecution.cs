using System;

public class TaskExecutor
{
    private static readonly int MaxRetries = 3;

    public void ExecuteTask(Action task)
    {
        // 1. Comprobación de nulos
        if (task == null)
        {
            Console.WriteLine("[Error] La tarea es nula y no puede ejecutarse.");
            return;
        }

        int attempts = 0;
        bool success = false;

        // 2. Lógica de reintento simple
        while (attempts < MaxRetries && !success)
        {
            attempts++;
            try
            {
                // 3. Registro e intento de ejecución
                Console.WriteLine($"[Info] Intentando ejecutar la tarea (Intento {attempts}/{MaxRetries})...");
                task.Invoke();
                success = true;
                Console.WriteLine("[Info] Tarea completada con éxito.");
            }
            catch (Exception ex)
            {
                // 4. Manejo de excepciones adecuado para evitar bloqueos
                Console.WriteLine($"[Error] Fallo en la ejecución de la tarea: {ex.Message}");
                
                if (attempts >= MaxRetries)
                {
                    Console.WriteLine("[Error Crítico] Se alcanzó el número máximo de reintentos. La tarea falló permanentemente.");
                }
            }
        }
    }
}
