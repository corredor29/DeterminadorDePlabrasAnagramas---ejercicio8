# Verificar anagramas (C#)

## Descripción

Este programa en C# para consola permite determinar si dos palabras o textos son anagramas.

Dos palabras son anagramas si contienen las mismas letras con la misma frecuencia, pero en diferente orden.

---

## Reglas del problema

* Deben tener las mismas letras
* Deben tener la misma cantidad de cada letra
* No deben ser exactamente iguales
* No se tienen en cuenta los espacios
* No diferencia entre mayúsculas y minúsculas

---

## Ejemplos

```id="c7v1mz"
EsAnagrama("amor", "roma") -> true
EsAnagrama("rota", "otra") -> true
EsAnagrama("otra", "otra") -> false
```

---

## Funcionamiento

El programa:

1. Elimina espacios y convierte a minúsculas
2. Verifica si las cadenas son iguales
3. Compara longitudes
4. Ordena los caracteres de ambas palabras
5. Compara carácter por carácter

---

## Estructura

```id="y9k3qp"
EsAnagrama(string A, string B)
```

---

## Complejidad

* Tiempo: **O(n log n)** (por el ordenamiento)
* Espacio: **O(n)**

---

## Tecnologías usadas

* C#
* .NET
* Consola

---

## Autor

Felipe Corredor
Ejercicio de strings y algoritmos