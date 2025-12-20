pipeline {
    agent any
    environment {
        REGISTRY = 'localhost:5000'
        KUBE_REGISTRY = 'registry:5000'
        IMAGE_NAME = 'hello-service'
        KUBECONFIG_CREDENTIAL = credentials('k8s-lab-config')
    }
    stages {
        stage('Checkout') {
            steps {
                git branch: 'main',
                    url: 'https://github.com/duongdv06/hello-service.git'
            }
        }
        stage('Docker Build & Push') {
            steps {
                sh 'getent group docker'
                sh """
                    docker build -t ${KUBE_REGISTRY}/${IMAGE_NAME}:${env.BUILD_NUMBER} .
                    docker push ${KUBE_REGISTRY}/${IMAGE_NAME}:${env.BUILD_NUMBER}
                """
            }
        }
        stage('Kubernetes Deploy') {
            steps {
                withEnv([
            "KUBECONFIG=${KUBECONFIG_CREDENTIAL}",
            "IMAGE_TAG=${env.BUILD_NUMBER}" // Define the parameter value here
        ]) {
            sh """helm upgrade --install hello-service ./hello-chart     \
            --namespace team-a    \
            --set image.tag=${env.BUILD_NUMBER}   \
            --set image.repository=${KUBE_REGISTRY}/${IMAGE_NAME}"""

                    // Still keep this to verify the health!
                    sh 'kubectl rollout status deployment/hello-service -n team-a'
                    }
            }
        }
    }
}
