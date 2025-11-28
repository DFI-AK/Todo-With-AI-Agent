module.exports = {
    "/api": {
        target: process.env["services__todo-api__public__0"],
        secure: process.env["NODE_ENV"] !== "development",
        pathRewrite: {
            "^/api": ""
        }
    },
}