import Product from './components/Product';
import { useState } from 'react';
import { useEffect } from 'react';

function App() {
  const [products, setProducts] = useState([]);
  
  const handleIncreasePrice = (id) => {
    console.log("Info: Requested increase price for Product Id = " + id);

    const product = products.find(p => p.id === id);
    const newPrice = product.price + 50;

    fetch(`http://localhost:5000/api/products/${id}/price`, {
      method: "PATCH",
      headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify({ newPrice: newPrice })
      })
      .then((response) => {
        if (!response.ok) {
          throw new Error("HTTP error: " + response.status);
      }

      setProducts(previousProducts => {
        return previousProducts.map(product => {
          if (product.id === id) {
            return { ...product, price: newPrice };
          } else {
            return product;
          }
        });
      });
    })
    .catch((error) => console.error("Failed to update product price", error));
  };

  const totalValue = products.reduce(
    (sum, product) => sum + product.price, 0
  );

  useEffect(() => {
    fetch("http://localhost:5000/api/products")
      .then((response) => {
        if (!response.ok) {
          throw new Error("HTTP error: " + response.status);
        }
        return response.json();
      })
      .then((data) => setProducts(data))
      .catch((error) => console.error("Failed to fetch products", error));
  }, []);

  return (
    <section id="center">
      <div>
        <h1>Product Management</h1>
        <p>Welcome to my first React application.</p>

        {products.map((product) => (
          <Product
            key={product.id}
            id={product.id}
            name={product.name}
            price={product.price}
            onIncreasePrice={handleIncreasePrice}
          />
        ))}
        <div>Total Value: {totalValue} kr.</div>
      </div>
    </section>
  );
}

export default App;