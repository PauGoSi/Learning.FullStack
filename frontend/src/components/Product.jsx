

function Product({name, price, onIncreasePrice, id}) {
    
    return (
        <div>
            <h2>{name}</h2>
            <p>{price} kr.</p>
            <button onClick={() => onIncreasePrice(id)}>
                Increase price
            </button>
        </div>
    )
}
export default Product;