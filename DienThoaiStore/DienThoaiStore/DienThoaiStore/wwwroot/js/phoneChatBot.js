document.addEventListener('DOMContentLoaded', function () {
    // DOM Elements
    const chatbotToggle = document.getElementById('chatbot-toggle');
    const chatbotContainer = document.getElementById('chatbot-container');
    const chatbotClose = document.getElementById('chatbot-close');
    const chatbotMessages = document.getElementById('chatbot-messages');
    const chatbotInput = document.getElementById('chatbot-input-field');
    const chatbotSend = document.getElementById('chatbot-send');

    // Initial bot message
    const initialMessage = `
    📱 Xin chào! Tôi là trợ lý AI thông minh cho cửa hàng điện thoại với khả năng tìm kiếm siêu nhanh!
    
    🔍 <strong>Các loại tìm kiếm tôi hỗ trợ:</strong>
    
    🏭 <strong>Theo hãng sản xuất:</strong>
    • "Điện thoại Apple"
    • "Samsung có những model nào?"
    • "Điện thoại hãng Xiaomi"
    
    📊 <strong>Theo danh mục:</strong>
    • "Điện thoại flagship"
    • "Smartphone giá rẻ"
    • "Máy tính bảng"
    
    💰 <strong>Theo giá:</strong>
    • "Điện thoại dưới 5 triệu"
    • "Smartphone tầm 10-15 triệu"
    • "Sản phẩm cao cấp"
    
    🎨 <strong>Theo màu sắc:</strong>
    • "Điện thoại màu đen"
    • "Tìm điện thoại màu xanh"
    
    💾 <strong>Theo dung lượng:</strong>
    • "Điện thoại 128GB"
    • "Tìm máy bộ nhớ 256GB"
    
    ⭐ <strong>Kết hợp:</strong>
    • "Điện thoại Samsung giá dưới 10 triệu"
    • "iPhone màu đen dung lượng 128GB"
  `;

    // Add initial message
    addBotMessage(initialMessage);

    // Toggle chatbot
    chatbotToggle.addEventListener('click', function () {
        chatbotContainer.classList.toggle('active');
    });

    // Close chatbot
    chatbotClose.addEventListener('click', function () {
        chatbotContainer.classList.remove('active');
    });

    // Send message on button click
    chatbotSend.addEventListener('click', sendMessage);

    // Send message on Enter key
    chatbotInput.addEventListener('keypress', function (e) {
        if (e.key === 'Enter') {
            sendMessage();
        }
    });

    // Function to send message
    function sendMessage() {
        const message = chatbotInput.value.trim();
        if (message === '') return;

        // Add user message
        addUserMessage(message);
        chatbotInput.value = '';

        // Show loading
        showLoading();

        // Process message (simulate delay)
        setTimeout(() => {
            // Remove loading
            removeLoading();

            // Process the message and get response
            processUserMessage(message);
        }, 1000);
    }

    // Function to add user message
    function addUserMessage(text) {
        const messageDiv = document.createElement('div');
        messageDiv.className = 'message user';
        messageDiv.innerHTML = `
      <div class="message-content">${text}</div>
    `;
        chatbotMessages.appendChild(messageDiv);
        scrollToBottom();
    }

    // Function to add bot message
    function addBotMessage(text) {
        const messageDiv = document.createElement('div');
        messageDiv.className = 'message bot';
        messageDiv.innerHTML = `
      <div class="message-content">${text}</div>
    `;
        chatbotMessages.appendChild(messageDiv);
        scrollToBottom();
    }

    // Function to show loading indicator
    function showLoading() {
        const loadingDiv = document.createElement('div');
        loadingDiv.className = 'message bot';
        loadingDiv.id = 'chatbot-loading';
        loadingDiv.innerHTML = `
      <div class="message-content">
        <div class="loading-dots">
          <span></span>
          <span></span>
          <span></span>
        </div>
      </div>
    `;
        chatbotMessages.appendChild(loadingDiv);
        scrollToBottom();
    }

    // Function to remove loading indicator
    function removeLoading() {
        const loadingElement = document.getElementById('chatbot-loading');
        if (loadingElement) {
            loadingElement.remove();
        }
    }

    // Function to scroll to bottom of messages
    function scrollToBottom() {
        chatbotMessages.scrollTop = chatbotMessages.scrollHeight;
    }

    // Function to process user message and generate response
    function processUserMessage(message) {
        // Convert to lowercase for easier processing
        const lowerMessage = message.toLowerCase();

        // Check for common queries
        if (lowerMessage.includes('chào') || lowerMessage.includes('hello') || lowerMessage.includes('hi')) {
            addBotMessage('Xin chào! Tôi có thể giúp gì cho bạn về điện thoại và phụ kiện?');
        }
        else if (lowerMessage.includes('cảm ơn') || lowerMessage.includes('thanks')) {
            addBotMessage('Không có gì! Nếu bạn cần thêm thông tin gì, cứ hỏi tôi nhé! 😊');
        }
        else if (lowerMessage.includes('hãng') || lowerMessage.includes('brand')) {
            handleBrandQuery(message);
        }
        else if (lowerMessage.includes('giá') || lowerMessage.includes('price') || lowerMessage.includes('tầm giá')) {
            handlePriceQuery(message);
        }
        else if (lowerMessage.includes('màu') || lowerMessage.includes('color')) {
            handleColorQuery(message);
        }
        else if (lowerMessage.includes('dung lượng') || lowerMessage.includes('gb') || lowerMessage.includes('storage')) {
            handleStorageQuery(message);
        }
        else if (lowerMessage.includes('tìm') || lowerMessage.includes('kiếm') || lowerMessage.includes('search')) {
            handleSearchQuery(message);
        }
        else {
            // Default response or call to API for complex queries
            handleDefaultQuery(message);
        }
    }

    // Handle brand queries
    function handleBrandQuery(message) {
        // In a real app, you would fetch this from your API
        const brands = ['Apple', 'Samsung', 'Xiaomi', 'Oppo', 'Vivo', 'Realme', 'Nokia'];
        const matchedBrands = brands.filter(brand =>
            message.toLowerCase().includes(brand.toLowerCase())
        );

        if (matchedBrands.length > 0) {
            // Fetch products for this brand from API
            fetchProductsByBrand(matchedBrands[0]);
        } else {
            addBotMessage(`Chúng tôi có các hãng điện thoại sau: ${brands.join(', ')}. Bạn quan tâm đến hãng nào?`);
        }
    }

    // Handle price queries
    function handlePriceQuery(message) {
        // Extract price range from message
        const priceRanges = [
            { text: 'dưới 5 triệu', min: 0, max: 5000000 },
            { text: '5-10 triệu', min: 5000000, max: 10000000 },
            { text: '10-15 triệu', min: 10000000, max: 15000000 },
            { text: 'trên 15 triệu', min: 15000000, max: Infinity }
        ];

        const matchedRange = priceRanges.find(range =>
            message.toLowerCase().includes(range.text)
        );

        if (matchedRange) {
            // Fetch products in this price range from API
            fetchProductsByPrice(matchedRange.min, matchedRange.max);
        } else {
            addBotMessage('Bạn đang tìm điện thoại trong khoảng giá nào? Ví dụ: "điện thoại dưới 5 triệu", "smartphone tầm 10-15 triệu"');
        }
    }

    // Handle color queries
    function handleColorQuery(message) {
        const colors = ['đen', 'trắng', 'xanh', 'đỏ', 'tím', 'vàng', 'hồng', 'bạc'];
        const matchedColor = colors.find(color =>
            message.toLowerCase().includes(color)
        );

        if (matchedColor) {
            // Fetch products with this color from API
            fetchProductsByColor(matchedColor);
        } else {
            addBotMessage(`Chúng tôi có điện thoại nhiều màu sắc: ${colors.join(', ')}. Bạn thích màu nào?`);
        }
    }

    // Handle storage queries
    function handleStorageQuery(message) {
        const storageOptions = ['64GB', '128GB', '256GB', '512GB', '1TB'];
        const matchedStorage = storageOptions.find(storage =>
            message.toLowerCase().includes(storage.toLowerCase())
        );

        if (matchedStorage) {
            // Fetch products with this storage from API
            fetchProductsByStorage(matchedStorage);
        } else {
            addBotMessage(`Các tùy chọn dung lượng phổ biến: ${storageOptions.join(', ')}. Bạn cần dung lượng bao nhiêu?`);
        }
    }

    // Handle search queries
    function handleSearchQuery(message) {
        // Extract keywords and search from API
        const searchTerm = message.replace(/tìm|kiếm/g, '').trim();
        if (searchTerm) {
            fetchProductsBySearch(searchTerm);
        } else {
            addBotMessage('Bạn muốn tìm kiếm sản phẩm nào? Ví dụ: "Tìm iPhone 13", "Kiếm điện thoại chụp ảnh đẹp"');
        }
    }

    // Handle default queries
    function handleDefaultQuery(message) {
        // In a real app, you might call an AI API here
        addBotMessage(`Tôi đã nhận được yêu cầu: "${message}". Đang tìm kiếm thông tin phù hợp...`);

        // Simulate API call
        setTimeout(() => {
            // This would be replaced with actual API call
            const sampleProducts = [
                {
                    id: 1,
                    name: 'iPhone 13 128GB',
                    price: '20.990.000đ',
                    brand: 'Apple',
                    image: 'https://example.com/iphone13.jpg',
                    url: '/products/1'
                },
                {
                    id: 2,
                    name: 'Samsung Galaxy S21 FE',
                    price: '12.990.000đ',
                    brand: 'Samsung',
                    image: 'https://example.com/s21fe.jpg',
                    url: '/products/2'
                }
            ];

            showProductResults(sampleProducts);
        }, 1500);
    }

    // Function to fetch products by brand (simulated)
    function fetchProductsByBrand(brand) {
        addBotMessage(`Đang tìm điện thoại hãng ${brand}...`);

        // Simulate API call
        setTimeout(() => {
            // This would be replaced with actual API call to your ASP.NET Core API
            const sampleProducts = [
                {
                    id: 1,
                    name: `${brand} Model A`,
                    price: '10.990.000đ',
                    brand: brand,
                    image: 'https://example.com/phone1.jpg',
                    url: '/products/1'
                },
                {
                    id: 2,
                    name: `${brand} Model B`,
                    price: '15.990.000đ',
                    brand: brand,
                    image: 'https://example.com/phone2.jpg',
                    url: '/products/2'
                }
            ];

            showProductResults(sampleProducts);
        }, 1000);
    }

    // Function to fetch products by price (simulated)
    function fetchProductsByPrice(minPrice, maxPrice) {
        addBotMessage(`Đang tìm điện thoại từ ${formatPrice(minPrice)} đến ${formatPrice(maxPrice)}...`);

        // Simulate API call
        setTimeout(() => {
            // This would be replaced with actual API call
            const sampleProducts = [
                {
                    id: 3,
                    name: 'Xiaomi Redmi Note 11',
                    price: '5.490.000đ',
                    brand: 'Xiaomi',
                    image: 'https://example.com/redmi11.jpg',
                    url: '/products/3'
                },
                {
                    id: 4,
                    name: 'Realme 9 Pro',
                    price: '7.990.000đ',
                    brand: 'Realme',
                    image: 'https://example.com/realme9.jpg',
                    url: '/products/4'
                }
            ];

            showProductResults(sampleProducts);
        }, 1000);
    }

    // Function to fetch products by color (simulated)
    function fetchProductsByColor(color) {
        addBotMessage(`Đang tìm điện thoại màu ${color}...`);

        // Simulate API call
        setTimeout(() => {
            // This would be replaced with actual API call
            const sampleProducts = [
                {
                    id: 5,
                    name: 'Oppo Reno 7',
                    price: '11.990.000đ',
                    brand: 'Oppo',
                    color: color,
                    image: 'https://example.com/reno7.jpg',
                    url: '/products/5'
                }
            ];

            showProductResults(sampleProducts);
        }, 1000);
    }

    // Function to fetch products by storage (simulated)
    function fetchProductsByStorage(storage) {
        addBotMessage(`Đang tìm điện thoại dung lượng ${storage}...`);

        // Simulate API call
        setTimeout(() => {
            // This would be replaced with actual API call
            const sampleProducts = [
                {
                    id: 6,
                    name: 'iPhone 14 Pro',
                    price: '28.990.000đ',
                    brand: 'Apple',
                    storage: storage,
                    image: 'https://example.com/iphone14.jpg',
                    url: '/products/6'
                }
            ];

            showProductResults(sampleProducts);
        }, 1000);
    }

    // Function to fetch products by search term (simulated)
    function fetchProductsBySearch(term) {
        addBotMessage(`Đang tìm kiếm "${term}"...`);

        // Simulate API call
        setTimeout(() => {
            // This would be replaced with actual API call
            const sampleProducts = [
                {
                    id: 7,
                    name: term + ' Model X',
                    price: '9.990.000đ',
                    brand: 'Samsung',
                    image: 'https://example.com/modelx.jpg',
                    url: '/products/7'
                }
            ];

            showProductResults(sampleProducts);
        }, 1000);
    }

    // Function to show product results
    function showProductResults(products) {
        if (products.length === 0) {
            addBotMessage('Không tìm thấy sản phẩm phù hợp. Bạn có thể thử tìm kiếm với từ khóa khác.');
            return;
        }

        let message = `Tìm thấy ${products.length} sản phẩm phù hợp:`;

        const productsHTML = products.map(product => `
      <div class="product-card">
        <a href="${product.url}">
          <img src="${product.image}" alt="${product.name}">
          <h4>${product.name}</h4>
          <div class="brand">${product.brand}</div>
          <div class="price">${product.price}</div>
        </a>
      </div>
    `).join('');

        addBotMessage(message + productsHTML);
    }

    // Helper function to format price
    function formatPrice(price) {
        if (price === Infinity) return 'trên 15 triệu';
        return new Intl.NumberFormat('vi-VN', {
            style: 'currency',
            currency: 'VND',
            maximumFractionDigits: 0
        }).format(price).replace('₫', '') + 'đ';
    }

    // In a real app, you would make actual API calls like this:
    /*
    function fetchRealProductsFromAPI(endpoint, params) {
      fetch(`/api/products/${endpoint}?${new URLSearchParams(params)}`)
        .then(response => response.json())
        .then(data => showProductResults(data))
        .catch(error => {
          console.error('Error fetching products:', error);
          addBotMessage('Có lỗi xảy ra khi tìm kiếm sản phẩm. Vui lòng thử lại sau.');
        });
    }
    */
});