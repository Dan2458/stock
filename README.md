# Financial Stock & Comment Management API

A high-performance .NET 10 Web API built to manage stock market assets and track user-contributed sentiment, analysis, and comments. This system leverages Entity Framework Core and SQL Server, featuring deep relational data structures and optimized bulk-data processing capabilities.

##  Key Features
* **Full CRUD Support:** Complete management for Stocks and Comments.
* **Relational Integrity:** Comments are strongly linked to Stocks via Foreign Key constraints (`StockId`).
* **Smart Model Binding:** Endpoints dynamically detect, deserialize, and process both single JSON objects and bulk JSON arrays sequentially.
* **Eager Loading:** Database queries leverage `.Include()` to pull nested relational arrays in a single, optimized database round-trip.

---

## API Testing & Endpoints

### 1. Stocks Endpoint (`/api/stock`)

#### 🔹 GET - Fetch All Stocks (With Nested Comments)
Retrieves a complete list of stocks. Thanks to Eager Loading, any comments attached to a stock will appear automatically nested inside the response object.
* **URL:** `http://localhost:5281/api/stock`
* **Method:** `GET`

#### 🔹 POST - Bulk Add Stocks
Populate your database instantly by sending an array of objects.
* **URL:** `http://localhost:5281/api/stock`
* **Method:** `POST`
* **Payload Examples:** Supports a single stock object `{...}` or an array of stocks `[...]`.

---

### 2. Comments Endpoint (`/api/comment`)

#### 🔹 GET - Fetch All Comments
* **URL:** `http://localhost:5281/api/comment`
* **Method:** `GET`

#### 🔹 POST - Add Comments to a Stock (Single or Bulk)
This endpoint verifies the stock exists via its integer ID before persisting comments. It features smart routing and dynamically handles single reviews or batch analyst dumps.

* **URL:** `http://localhost:5281/api/comment/{stockId}`  *(Replace `{stockId}` with a valid database ID, e.g., `4`)*
* **Method:** `POST`

##### Payload Option A: Single Comment Object
```json
{
  "Title": "Great Long Term Hold",
  "Content": "This company has incredibly strong cash flows and consistent dividend growth. Buying more on the next dip."
}