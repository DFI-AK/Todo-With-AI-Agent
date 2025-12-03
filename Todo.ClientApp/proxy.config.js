module.exports = {
    "/todo": {
        target: process.env["services__todo-api__public__0"],
        secure: process.env["NODE_ENV"] !== "development",
        changeOrigin: true
    },
    "/auth": {
        target: process.env["services__auth-api__authentication__0"],
        secure: process.env["NODE_ENV"] !== 'development',
        changeOrigin: true
    }
}