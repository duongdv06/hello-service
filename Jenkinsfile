pipeline {
    agent any
    environment {
        REGISTRY = "registry:5000"
        APP_NAME = "hello-service"
        IMAGE_TAG = "${env.BUILD_NUMBER}" // Use Jenkins build number as tag
        KUBECONFIG_CREDENTIAL = credentials('k8s-lab-config')
    }
    stages {
        stage('Build & Tag') {
            steps {
                sh "docker build -t ${REGISTRY}/${APP_NAME}:${IMAGE_TAG} ."
                sh "docker tag ${REGISTRY}/${APP_NAME}:${IMAGE_TAG} ${REGISTRY}/${APP_NAME}:latest"
            }
        }
        stage('Push to Local Registry') {
            steps {
                // Since it's a local insecure registry, we don't need 'docker login'
                sh "docker push ${REGISTRY}/${APP_NAME}:${IMAGE_TAG}"
                sh "docker push ${REGISTRY}/${APP_NAME}:latest"
            }
        }
        stage('Deploy to K8s') {
            steps {
                sh '''
                    export KUBECONFIG=$KUBECONFIG_CREDENTIAL
                    # Update the deployment with the new image tag
                    kubectl set image deployment/${APP_NAME} ${APP_NAME}=${REGISTRY}/${APP_NAME}:${IMAGE_TAG} -n team-a
                '''
            }
        }
    }
}