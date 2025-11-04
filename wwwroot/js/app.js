const { createApp } = Vue;

createApp({
    data() {
        return {
            activeTab: 'products',
            apiBaseUrl: window.location.origin + '/api',
            products: [],
            orders: [],
            posts: [],
            comments: [],
            selectedPost: null,
            showProductForm: false,
            showOrderForm: false,
            editingProduct: null,
            productForm: {
                name: '',
                price: 0,
                category: ''
            },
            orderForm: {
                customerName: '',
                items: [{ productId: '', quantity: 1 }]
            },
            commentForm: {
                author: '',
                text: ''
            },
            message: null,
            messageType: null
        }
    },
    mounted() {
        this.loadProducts();
        this.loadOrders();
        this.loadPosts();
    },
    computed: {
        calculateOrderTotal() {
            return this.orderForm.items.reduce((total, item) => {
                const product = this.products.find(p => p.id === parseInt(item.productId));
                if (product && item.quantity > 0) {
                    return total + (product.price * item.quantity);
                }
                return total;
            }, 0);
        }
    },
    watch: {
        selectedPost(newPost) {
            if (newPost && newPost.id) {
                this.loadComments(newPost.id);
            }
        }
    },
    methods: {
        async apiCall(method, endpoint, data = null) {
            try {
                const config = {
                    method,
                    url: `${this.apiBaseUrl}${endpoint}`,
                    headers: {
                        'Content-Type': 'application/json'
                    }
                };
                if (data) {
                    config.data = data;
                }
                const response = await axios(config);
                return response.data;
            } catch (error) {
                console.error('API Error:', error);
                const errorMessage = error.response?.data?.message || error.response?.data || error.message || 'Có lỗi xảy ra';
                this.showMessage(errorMessage, 'error');
                throw error;
            }
        },

        showMessage(text, type = 'success') {
            this.message = text;
            this.messageType = type;
            setTimeout(() => {
                this.message = null;
                this.messageType = null;
            }, 5000);
        },

        async loadProducts() {
            try {
                this.products = await this.apiCall('get', '/products');
            } catch (error) {
                console.error('Error loading products:', error);
            }
        },

        async saveProduct() {
            try {
                const productData = {
                    id: this.editingProduct ? this.editingProduct.id : 0,
                    name: this.productForm.name,
                    price: parseFloat(this.productForm.price),
                    category: this.productForm.category
                };

                if (this.editingProduct) {
                    await this.apiCall('put', `/products/${this.editingProduct.id}`, productData);
                    this.showMessage('Cập nhật sản phẩm thành công!');
                } else {
                    await this.apiCall('post', '/products', productData);
                    this.showMessage('Thêm sản phẩm thành công!');
                }
                this.cancelProductForm();
                await this.loadProducts();
            } catch (error) {
            }
        },

        editProduct(product) {
            this.editingProduct = product;
            this.productForm = {
                name: product.name,
                price: product.price,
                category: product.category
            };
            this.showProductForm = true;
            window.scrollTo({ top: 0, behavior: 'smooth' });
        },

        cancelProductForm() {
            this.showProductForm = false;
            this.editingProduct = null;
            this.productForm = {
                name: '',
                price: 0,
                category: ''
            };
        },

        async deleteProduct(id) {
            if (!confirm('Bạn có chắc chắn muốn xóa sản phẩm này?')) {
                return;
            }
            try {
                await this.apiCall('delete', `/products/${id}`);
                this.showMessage('Xóa sản phẩm thành công!');
                await this.loadProducts();
            } catch (error) {
            }
        },

        async loadOrders() {
            try {
                this.orders = await this.apiCall('get', '/orders');
            } catch (error) {
                console.error('Error loading orders:', error);
            }
        },

        addOrderItem() {
            this.orderForm.items.push({ productId: '', quantity: 1 });
        },

        removeOrderItem(index) {
            if (this.orderForm.items.length > 1) {
                this.orderForm.items.splice(index, 1);
            } else {
                this.showMessage('Đơn hàng phải có ít nhất một sản phẩm', 'error');
            }
        },

        async createOrder() {
            try {
                if (!this.orderForm.customerName.trim()) {
                    this.showMessage('Vui lòng nhập tên khách hàng', 'error');
                    return;
                }

                const hasValidItems = this.orderForm.items.some(item => 
                    item.productId && item.quantity > 0
                );

                if (!hasValidItems) {
                    this.showMessage('Vui lòng thêm ít nhất một sản phẩm với số lượng > 0', 'error');
                    return;
                }

                const orderData = {
                    customerName: this.orderForm.customerName,
                    items: this.orderForm.items
                        .filter(item => item.productId && item.quantity > 0)
                        .map(item => ({
                            productId: parseInt(item.productId),
                            quantity: parseInt(item.quantity)
                        }))
                };

                await this.apiCall('post', '/orders', orderData);
                this.showMessage('Tạo đơn hàng thành công!');
                this.cancelOrderForm();
                await this.loadOrders();
            } catch (error) {
            }
        },

        cancelOrderForm() {
            this.showOrderForm = false;
            this.orderForm = {
                customerName: '',
                items: [{ productId: '', quantity: 1 }]
            };
        },

        async loadPosts() {
            try {
                this.posts = await this.apiCall('get', '/posts');
            } catch (error) {
                console.error('Error loading posts:', error);
            }
        },

        async selectPost(postId) {
            try {
                const post = await this.apiCall('get', `/posts/${postId}`);
                this.selectedPost = post;
                await this.loadComments(postId);
                window.scrollTo({ top: 0, behavior: 'smooth' });
            } catch (error) {
            }
        },

        async loadComments(postId) {
            try {
                this.comments = await this.apiCall('get', `/posts/${postId}/comments`);
            } catch (error) {
                console.error('Error loading comments:', error);
                this.comments = [];
            }
        },

        async addComment() {
            if (!this.selectedPost) return;
            
            if (!this.commentForm.author.trim()) {
                this.showMessage('Vui lòng nhập tên tác giả', 'error');
                return;
            }

            if (!this.commentForm.text.trim()) {
                this.showMessage('Vui lòng nhập nội dung bình luận', 'error');
                return;
            }

            try {
                await this.apiCall('post', `/posts/${this.selectedPost.id}/comments`, {
                    author: this.commentForm.author.trim(),
                    text: this.commentForm.text.trim()
                });
                this.showMessage('Thêm bình luận thành công!');
                this.commentForm = {
                    author: '',
                    text: ''
                };
                await this.loadComments(this.selectedPost.id);
            } catch (error) {
            }
        },

        formatPrice(price) {
            return new Intl.NumberFormat('vi-VN', {
                style: 'currency',
                currency: 'VND'
            }).format(price);
        },

        formatDate(dateString) {
            const date = new Date(dateString);
            return date.toLocaleDateString('vi-VN', {
                year: 'numeric',
                month: 'long',
                day: 'numeric',
                hour: '2-digit',
                minute: '2-digit'
            });
        }
    }
}).mount('#app');
