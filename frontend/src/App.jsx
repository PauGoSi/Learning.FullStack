import Product from './components/Product';
import { useState } from 'react';
import { useEffect } from 'react';

function App() {

  const [products, setProducts] = useState([
    { id: 1, name: "Laptop", price: 200 },
    { id: 2, name: "Mouse", price: 50 },
    { id: 3, name: "Keyboard", price: 100 }
  ]);

  
  const handleIncreasePrice = (id) => {
    console.log("Info: Requested increase price for Product Id = " + id);
    setProducts(previousProducts => {
      return previousProducts.map(product => {

        // Hvis product.id er lig med id:
        // Returnér et nyt produkt med en prisforhøjelse på 50 kr.
        if (product.id === id) {
          return { ...product, price: product.price + 50 };
        }
        // Ellers:
        // Returnér det uændrede produkt.
        else {
          return { ...product};
        }
      });
    });
  };
  const totalValue = products.reduce(
    (sum, product) => sum + product.price, 0
  );
  useEffect(() => {
        console.log("App mounted");
    }, []);
    useEffect(() => {
        console.log("Products changed");
    }, [products]);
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