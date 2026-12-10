/*
 * Copyright (c) 2018 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Tdmq.V20200217
{

   using System.Threading.Tasks;
   using TencentCloud.Tdmq.V20200217.Models;

   public class TdmqClient : TencentCloud.Common.AbstractClient{

       private const string endpoint = "tdmq.intl.tencentcloudapi.com";
       private const string version = "2020-02-17";
       private const string sdkVersion = "SDK_NET_3.0.1444";

        /// <summary>
        /// Client constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        public TdmqClient(TencentCloud.Common.Credential credential, string region)
            : this(credential, region, new TencentCloud.Common.Profile.ClientProfile { Language = TencentCloud.Common.Profile.Language.EN_US })
        {

        }

        /// <summary>
        /// Client Constructor.
        /// </summary>
        /// <param name="credential">Credentials.</param>
        /// <param name="region">Region name, such as "ap-guangzhou".</param>
        /// <param name="profile">Client profiles.</param>
        public TdmqClient(TencentCloud.Common.Credential credential, string region, TencentCloud.Common.Profile.ClientProfile profile)
            : base(endpoint, version, credential, region, profile)
        {
            SdkVersion = sdkVersion;
        }

        /// <summary>
        /// This API is used to acknowledge the message in the specified topic by the provided `MessageID`.
        /// </summary>
        /// <param name="req"><see cref="AcknowledgeMessageRequest"/></param>
        /// <returns><see cref="AcknowledgeMessageResponse"/></returns>
        public Task<AcknowledgeMessageResponse> AcknowledgeMessage(AcknowledgeMessageRequest req)
        {
            return InternalRequestAsync<AcknowledgeMessageResponse>(req, "AcknowledgeMessage");
        }

        /// <summary>
        /// This API is used to acknowledge the message in the specified topic by the provided `MessageID`.
        /// </summary>
        /// <param name="req"><see cref="AcknowledgeMessageRequest"/></param>
        /// <returns><see cref="AcknowledgeMessageResponse"/></returns>
        public AcknowledgeMessageResponse AcknowledgeMessageSync(AcknowledgeMessageRequest req)
        {
            return InternalRequestAsync<AcknowledgeMessageResponse>(req, "AcknowledgeMessage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to clear the messages in the CMQ message queue.
        /// </summary>
        /// <param name="req"><see cref="ClearCmqQueueRequest"/></param>
        /// <returns><see cref="ClearCmqQueueResponse"/></returns>
        public Task<ClearCmqQueueResponse> ClearCmqQueue(ClearCmqQueueRequest req)
        {
            return InternalRequestAsync<ClearCmqQueueResponse>(req, "ClearCmqQueue");
        }

        /// <summary>
        /// This API is used to clear the messages in the CMQ message queue.
        /// </summary>
        /// <param name="req"><see cref="ClearCmqQueueRequest"/></param>
        /// <returns><see cref="ClearCmqQueueResponse"/></returns>
        public ClearCmqQueueResponse ClearCmqQueueSync(ClearCmqQueueRequest req)
        {
            return InternalRequestAsync<ClearCmqQueueResponse>(req, "ClearCmqQueue")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to clear the message tags of a subscriber.
        /// </summary>
        /// <param name="req"><see cref="ClearCmqSubscriptionFilterTagsRequest"/></param>
        /// <returns><see cref="ClearCmqSubscriptionFilterTagsResponse"/></returns>
        public Task<ClearCmqSubscriptionFilterTagsResponse> ClearCmqSubscriptionFilterTags(ClearCmqSubscriptionFilterTagsRequest req)
        {
            return InternalRequestAsync<ClearCmqSubscriptionFilterTagsResponse>(req, "ClearCmqSubscriptionFilterTags");
        }

        /// <summary>
        /// This API is used to clear the message tags of a subscriber.
        /// </summary>
        /// <param name="req"><see cref="ClearCmqSubscriptionFilterTagsRequest"/></param>
        /// <returns><see cref="ClearCmqSubscriptionFilterTagsResponse"/></returns>
        public ClearCmqSubscriptionFilterTagsResponse ClearCmqSubscriptionFilterTagsSync(ClearCmqSubscriptionFilterTagsRequest req)
        {
            return InternalRequestAsync<ClearCmqSubscriptionFilterTagsResponse>(req, "ClearCmqSubscriptionFilterTags")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="CreateCmqQueueRequest"/></param>
        /// <returns><see cref="CreateCmqQueueResponse"/></returns>
        public Task<CreateCmqQueueResponse> CreateCmqQueue(CreateCmqQueueRequest req)
        {
            return InternalRequestAsync<CreateCmqQueueResponse>(req, "CreateCmqQueue");
        }

        /// <summary>
        /// This API is used to create a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="CreateCmqQueueRequest"/></param>
        /// <returns><see cref="CreateCmqQueueResponse"/></returns>
        public CreateCmqQueueResponse CreateCmqQueueSync(CreateCmqQueueRequest req)
        {
            return InternalRequestAsync<CreateCmqQueueResponse>(req, "CreateCmqQueue")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a CMQ subscription.
        /// </summary>
        /// <param name="req"><see cref="CreateCmqSubscribeRequest"/></param>
        /// <returns><see cref="CreateCmqSubscribeResponse"/></returns>
        public Task<CreateCmqSubscribeResponse> CreateCmqSubscribe(CreateCmqSubscribeRequest req)
        {
            return InternalRequestAsync<CreateCmqSubscribeResponse>(req, "CreateCmqSubscribe");
        }

        /// <summary>
        /// This API is used to create a CMQ subscription.
        /// </summary>
        /// <param name="req"><see cref="CreateCmqSubscribeRequest"/></param>
        /// <returns><see cref="CreateCmqSubscribeResponse"/></returns>
        public CreateCmqSubscribeResponse CreateCmqSubscribeSync(CreateCmqSubscribeRequest req)
        {
            return InternalRequestAsync<CreateCmqSubscribeResponse>(req, "CreateCmqSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="CreateCmqTopicRequest"/></param>
        /// <returns><see cref="CreateCmqTopicResponse"/></returns>
        public Task<CreateCmqTopicResponse> CreateCmqTopic(CreateCmqTopicRequest req)
        {
            return InternalRequestAsync<CreateCmqTopicResponse>(req, "CreateCmqTopic");
        }

        /// <summary>
        /// This API is used to create a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="CreateCmqTopicRequest"/></param>
        /// <returns><see cref="CreateCmqTopicResponse"/></returns>
        public CreateCmqTopicResponse CreateCmqTopicSync(CreateCmqTopicRequest req)
        {
            return InternalRequestAsync<CreateCmqTopicResponse>(req, "CreateCmqTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a TDMQ namespace.
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public Task<CreateEnvironmentResponse> CreateEnvironment(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment");
        }

        /// <summary>
        /// This API is used to create a TDMQ namespace.
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRequest"/></param>
        /// <returns><see cref="CreateEnvironmentResponse"/></returns>
        public CreateEnvironmentResponse CreateEnvironmentSync(CreateEnvironmentRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentResponse>(req, "CreateEnvironment")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create an environment role.
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRoleRequest"/></param>
        /// <returns><see cref="CreateEnvironmentRoleResponse"/></returns>
        public Task<CreateEnvironmentRoleResponse> CreateEnvironmentRole(CreateEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentRoleResponse>(req, "CreateEnvironmentRole");
        }

        /// <summary>
        /// This API is used to create an environment role.
        /// </summary>
        /// <param name="req"><see cref="CreateEnvironmentRoleRequest"/></param>
        /// <returns><see cref="CreateEnvironmentRoleResponse"/></returns>
        public CreateEnvironmentRoleResponse CreateEnvironmentRoleSync(CreateEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<CreateEnvironmentRoleResponse>(req, "CreateEnvironmentRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This api is used to create a professional cluster with prepayment via api calls.
        /// </summary>
        /// <param name="req"><see cref="CreateProClusterRequest"/></param>
        /// <returns><see cref="CreateProClusterResponse"/></returns>
        public Task<CreateProClusterResponse> CreateProCluster(CreateProClusterRequest req)
        {
            return InternalRequestAsync<CreateProClusterResponse>(req, "CreateProCluster");
        }

        /// <summary>
        /// This api is used to create a professional cluster with prepayment via api calls.
        /// </summary>
        /// <param name="req"><see cref="CreateProClusterRequest"/></param>
        /// <returns><see cref="CreateProClusterResponse"/></returns>
        public CreateProClusterResponse CreateProClusterSync(CreateProClusterRequest req)
        {
            return InternalRequestAsync<CreateProClusterResponse>(req, "CreateProCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a TDMQ for RabbitMQ routing relationship.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQBindingRequest"/></param>
        /// <returns><see cref="CreateRabbitMQBindingResponse"/></returns>
        public Task<CreateRabbitMQBindingResponse> CreateRabbitMQBinding(CreateRabbitMQBindingRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQBindingResponse>(req, "CreateRabbitMQBinding");
        }

        /// <summary>
        /// This API is used to create a TDMQ for RabbitMQ routing relationship.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQBindingRequest"/></param>
        /// <returns><see cref="CreateRabbitMQBindingResponse"/></returns>
        public CreateRabbitMQBindingResponse CreateRabbitMQBindingSync(CreateRabbitMQBindingRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQBindingResponse>(req, "CreateRabbitMQBinding")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a TDMQ for RabbitMQ user.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQUserRequest"/></param>
        /// <returns><see cref="CreateRabbitMQUserResponse"/></returns>
        public Task<CreateRabbitMQUserResponse> CreateRabbitMQUser(CreateRabbitMQUserRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQUserResponse>(req, "CreateRabbitMQUser");
        }

        /// <summary>
        /// This API is used to create a TDMQ for RabbitMQ user.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQUserRequest"/></param>
        /// <returns><see cref="CreateRabbitMQUserResponse"/></returns>
        public CreateRabbitMQUserResponse CreateRabbitMQUserSync(CreateRabbitMQUserRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQUserResponse>(req, "CreateRabbitMQUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a RabbitMQ managed instance.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQVipInstanceRequest"/></param>
        /// <returns><see cref="CreateRabbitMQVipInstanceResponse"/></returns>
        public Task<CreateRabbitMQVipInstanceResponse> CreateRabbitMQVipInstance(CreateRabbitMQVipInstanceRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQVipInstanceResponse>(req, "CreateRabbitMQVipInstance");
        }

        /// <summary>
        /// This API is used to create a RabbitMQ managed instance.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQVipInstanceRequest"/></param>
        /// <returns><see cref="CreateRabbitMQVipInstanceResponse"/></returns>
        public CreateRabbitMQVipInstanceResponse CreateRabbitMQVipInstanceSync(CreateRabbitMQVipInstanceRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQVipInstanceResponse>(req, "CreateRabbitMQVipInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a TDMQ for RabbitMQ vhost.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="CreateRabbitMQVirtualHostResponse"/></returns>
        public Task<CreateRabbitMQVirtualHostResponse> CreateRabbitMQVirtualHost(CreateRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQVirtualHostResponse>(req, "CreateRabbitMQVirtualHost");
        }

        /// <summary>
        /// This API is used to create a TDMQ for RabbitMQ vhost.
        /// </summary>
        /// <param name="req"><see cref="CreateRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="CreateRabbitMQVirtualHostResponse"/></returns>
        public CreateRabbitMQVirtualHostResponse CreateRabbitMQVirtualHostSync(CreateRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<CreateRabbitMQVirtualHostResponse>(req, "CreateRabbitMQVirtualHost")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, refer to the API documentation [CreateRocketMQVipInstance](https://www.tencentcloud.com/document/api/1179/95721?from_cn_redirect=1). For 5.x clusters, refer to the API documentation [CreateInstance](https://www.tencentcloud.com/document/api/1493/97868?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQClusterRequest"/></param>
        /// <returns><see cref="CreateRocketMQClusterResponse"/></returns>
        public Task<CreateRocketMQClusterResponse> CreateRocketMQCluster(CreateRocketMQClusterRequest req)
        {
            return InternalRequestAsync<CreateRocketMQClusterResponse>(req, "CreateRocketMQCluster");
        }

        /// <summary>
        /// Create a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, refer to the API documentation [CreateRocketMQVipInstance](https://www.tencentcloud.com/document/api/1179/95721?from_cn_redirect=1). For 5.x clusters, refer to the API documentation [CreateInstance](https://www.tencentcloud.com/document/api/1493/97868?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQClusterRequest"/></param>
        /// <returns><see cref="CreateRocketMQClusterResponse"/></returns>
        public CreateRocketMQClusterResponse CreateRocketMQClusterSync(CreateRocketMQClusterRequest req)
        {
            return InternalRequestAsync<CreateRocketMQClusterResponse>(req, "CreateRocketMQCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Grant access by role.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateRole](https://www.tencentcloud.com/document/api/1493/98864?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQEnvironmentRoleRequest"/></param>
        /// <returns><see cref="CreateRocketMQEnvironmentRoleResponse"/></returns>
        public Task<CreateRocketMQEnvironmentRoleResponse> CreateRocketMQEnvironmentRole(CreateRocketMQEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<CreateRocketMQEnvironmentRoleResponse>(req, "CreateRocketMQEnvironmentRole");
        }

        /// <summary>
        /// Grant access by role.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateRole](https://www.tencentcloud.com/document/api/1493/98864?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQEnvironmentRoleRequest"/></param>
        /// <returns><see cref="CreateRocketMQEnvironmentRoleResponse"/></returns>
        public CreateRocketMQEnvironmentRoleResponse CreateRocketMQEnvironmentRoleSync(CreateRocketMQEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<CreateRocketMQEnvironmentRoleResponse>(req, "CreateRocketMQEnvironmentRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateConsumerGroup](https://www.tencentcloud.com/document/api/1493/97943?from_cn_redirect=1) to create a consumer group.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQGroupRequest"/></param>
        /// <returns><see cref="CreateRocketMQGroupResponse"/></returns>
        public Task<CreateRocketMQGroupResponse> CreateRocketMQGroup(CreateRocketMQGroupRequest req)
        {
            return InternalRequestAsync<CreateRocketMQGroupResponse>(req, "CreateRocketMQGroup");
        }

        /// <summary>
        /// This API is used to create a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateConsumerGroup](https://www.tencentcloud.com/document/api/1493/97943?from_cn_redirect=1) to create a consumer group.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQGroupRequest"/></param>
        /// <returns><see cref="CreateRocketMQGroupResponse"/></returns>
        public CreateRocketMQGroupResponse CreateRocketMQGroupSync(CreateRocketMQGroupRequest req)
        {
            return InternalRequestAsync<CreateRocketMQGroupResponse>(req, "CreateRocketMQGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateConsumerGroup](https://www.tencentcloud.com/document/api/1493/97943?from_cn_redirect=1) to create a consumer group.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQGroupV2Request"/></param>
        /// <returns><see cref="CreateRocketMQGroupV2Response"/></returns>
        public Task<CreateRocketMQGroupV2Response> CreateRocketMQGroupV2(CreateRocketMQGroupV2Request req)
        {
            return InternalRequestAsync<CreateRocketMQGroupV2Response>(req, "CreateRocketMQGroupV2");
        }

        /// <summary>
        /// This API is used to create a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateConsumerGroup](https://www.tencentcloud.com/document/api/1493/97943?from_cn_redirect=1) to create a consumer group.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQGroupV2Request"/></param>
        /// <returns><see cref="CreateRocketMQGroupV2Response"/></returns>
        public CreateRocketMQGroupV2Response CreateRocketMQGroupV2Sync(CreateRocketMQGroupV2Request req)
        {
            return InternalRequestAsync<CreateRocketMQGroupV2Response>(req, "CreateRocketMQGroupV2")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create a RocketMQ metadata migration task to batch create topics and consumer group data.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQMigrationTaskRequest"/></param>
        /// <returns><see cref="CreateRocketMQMigrationTaskResponse"/></returns>
        public Task<CreateRocketMQMigrationTaskResponse> CreateRocketMQMigrationTask(CreateRocketMQMigrationTaskRequest req)
        {
            return InternalRequestAsync<CreateRocketMQMigrationTaskResponse>(req, "CreateRocketMQMigrationTask");
        }

        /// <summary>
        /// Create a RocketMQ metadata migration task to batch create topics and consumer group data.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQMigrationTaskRequest"/></param>
        /// <returns><see cref="CreateRocketMQMigrationTaskResponse"/></returns>
        public CreateRocketMQMigrationTaskResponse CreateRocketMQMigrationTaskSync(CreateRocketMQMigrationTaskRequest req)
        {
            return InternalRequestAsync<CreateRocketMQMigrationTaskResponse>(req, "CreateRocketMQMigrationTask")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a RocketMQ namespace.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQNamespaceRequest"/></param>
        /// <returns><see cref="CreateRocketMQNamespaceResponse"/></returns>
        public Task<CreateRocketMQNamespaceResponse> CreateRocketMQNamespace(CreateRocketMQNamespaceRequest req)
        {
            return InternalRequestAsync<CreateRocketMQNamespaceResponse>(req, "CreateRocketMQNamespace");
        }

        /// <summary>
        /// This API is used to create a RocketMQ namespace.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQNamespaceRequest"/></param>
        /// <returns><see cref="CreateRocketMQNamespaceResponse"/></returns>
        public CreateRocketMQNamespaceResponse CreateRocketMQNamespaceSync(CreateRocketMQNamespaceRequest req)
        {
            return InternalRequestAsync<CreateRocketMQNamespaceResponse>(req, "CreateRocketMQNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create a role.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateRole](https://www.tencentcloud.com/document/api/1493/98864?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQRoleRequest"/></param>
        /// <returns><see cref="CreateRocketMQRoleResponse"/></returns>
        public Task<CreateRocketMQRoleResponse> CreateRocketMQRole(CreateRocketMQRoleRequest req)
        {
            return InternalRequestAsync<CreateRocketMQRoleResponse>(req, "CreateRocketMQRole");
        }

        /// <summary>
        /// Create a role.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateRole](https://www.tencentcloud.com/document/api/1493/98864?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQRoleRequest"/></param>
        /// <returns><see cref="CreateRocketMQRoleResponse"/></returns>
        public CreateRocketMQRoleResponse CreateRocketMQRoleSync(CreateRocketMQRoleRequest req)
        {
            return InternalRequestAsync<CreateRocketMQRoleResponse>(req, "CreateRocketMQRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Create RocketMQ topics in batches.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateTopic](https://www.tencentcloud.com/document/api/1493/97947?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQTopicRequest"/></param>
        /// <returns><see cref="CreateRocketMQTopicResponse"/></returns>
        public Task<CreateRocketMQTopicResponse> CreateRocketMQTopic(CreateRocketMQTopicRequest req)
        {
            return InternalRequestAsync<CreateRocketMQTopicResponse>(req, "CreateRocketMQTopic");
        }

        /// <summary>
        /// Create RocketMQ topics in batches.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateTopic](https://www.tencentcloud.com/document/api/1493/97947?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQTopicRequest"/></param>
        /// <returns><see cref="CreateRocketMQTopicResponse"/></returns>
        public CreateRocketMQTopicResponse CreateRocketMQTopicSync(CreateRocketMQTopicRequest req)
        {
            return InternalRequestAsync<CreateRocketMQTopicResponse>(req, "CreateRocketMQTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a RocketMQ topic.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateTopic](https://www.tencentcloud.com/document/api/1493/97947?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQTopicV2Request"/></param>
        /// <returns><see cref="CreateRocketMQTopicV2Response"/></returns>
        public Task<CreateRocketMQTopicV2Response> CreateRocketMQTopicV2(CreateRocketMQTopicV2Request req)
        {
            return InternalRequestAsync<CreateRocketMQTopicV2Response>(req, "CreateRocketMQTopicV2");
        }

        /// <summary>
        /// This API is used to create a RocketMQ topic.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateTopic](https://www.tencentcloud.com/document/api/1493/97947?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQTopicV2Request"/></param>
        /// <returns><see cref="CreateRocketMQTopicV2Response"/></returns>
        public CreateRocketMQTopicV2Response CreateRocketMQTopicV2Sync(CreateRocketMQTopicV2Request req)
        {
            return InternalRequestAsync<CreateRocketMQTopicV2Response>(req, "CreateRocketMQTopicV2")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a RocketMQ 4.x cluster.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateInstance](https://www.tencentcloud.com/document/api/1493/97868?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQVipInstanceRequest"/></param>
        /// <returns><see cref="CreateRocketMQVipInstanceResponse"/></returns>
        public Task<CreateRocketMQVipInstanceResponse> CreateRocketMQVipInstance(CreateRocketMQVipInstanceRequest req)
        {
            return InternalRequestAsync<CreateRocketMQVipInstanceResponse>(req, "CreateRocketMQVipInstance");
        }

        /// <summary>
        /// This API is used to create a RocketMQ 4.x cluster.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [CreateInstance](https://www.tencentcloud.com/document/api/1493/97868?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="CreateRocketMQVipInstanceRequest"/></param>
        /// <returns><see cref="CreateRocketMQVipInstanceResponse"/></returns>
        public CreateRocketMQVipInstanceResponse CreateRocketMQVipInstanceSync(CreateRocketMQVipInstanceRequest req)
        {
            return InternalRequestAsync<CreateRocketMQVipInstanceResponse>(req, "CreateRocketMQVipInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a role.
        /// </summary>
        /// <param name="req"><see cref="CreateRoleRequest"/></param>
        /// <returns><see cref="CreateRoleResponse"/></returns>
        public Task<CreateRoleResponse> CreateRole(CreateRoleRequest req)
        {
            return InternalRequestAsync<CreateRoleResponse>(req, "CreateRole");
        }

        /// <summary>
        /// This API is used to create a role.
        /// </summary>
        /// <param name="req"><see cref="CreateRoleRequest"/></param>
        /// <returns><see cref="CreateRoleResponse"/></returns>
        public CreateRoleResponse CreateRoleSync(CreateRoleRequest req)
        {
            return InternalRequestAsync<CreateRoleResponse>(req, "CreateRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to create a subscription to a topic.
        /// </summary>
        /// <param name="req"><see cref="CreateSubscriptionRequest"/></param>
        /// <returns><see cref="CreateSubscriptionResponse"/></returns>
        public Task<CreateSubscriptionResponse> CreateSubscription(CreateSubscriptionRequest req)
        {
            return InternalRequestAsync<CreateSubscriptionResponse>(req, "CreateSubscription");
        }

        /// <summary>
        /// This API is used to create a subscription to a topic.
        /// </summary>
        /// <param name="req"><see cref="CreateSubscriptionRequest"/></param>
        /// <returns><see cref="CreateSubscriptionResponse"/></returns>
        public CreateSubscriptionResponse CreateSubscriptionSync(CreateSubscriptionRequest req)
        {
            return InternalRequestAsync<CreateSubscriptionResponse>(req, "CreateSubscription")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to add a message topic in the specified partition and type.
        /// </summary>
        /// <param name="req"><see cref="CreateTopicRequest"/></param>
        /// <returns><see cref="CreateTopicResponse"/></returns>
        public Task<CreateTopicResponse> CreateTopic(CreateTopicRequest req)
        {
            return InternalRequestAsync<CreateTopicResponse>(req, "CreateTopic");
        }

        /// <summary>
        /// This API is used to add a message topic in the specified partition and type.
        /// </summary>
        /// <param name="req"><see cref="CreateTopicRequest"/></param>
        /// <returns><see cref="CreateTopicResponse"/></returns>
        public CreateTopicResponse CreateTopicSync(CreateTopicRequest req)
        {
            return InternalRequestAsync<CreateTopicResponse>(req, "CreateTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a cluster.
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterRequest"/></param>
        /// <returns><see cref="DeleteClusterResponse"/></returns>
        public Task<DeleteClusterResponse> DeleteCluster(DeleteClusterRequest req)
        {
            return InternalRequestAsync<DeleteClusterResponse>(req, "DeleteCluster");
        }

        /// <summary>
        /// This API is used to delete a cluster.
        /// </summary>
        /// <param name="req"><see cref="DeleteClusterRequest"/></param>
        /// <returns><see cref="DeleteClusterResponse"/></returns>
        public DeleteClusterResponse DeleteClusterSync(DeleteClusterRequest req)
        {
            return InternalRequestAsync<DeleteClusterResponse>(req, "DeleteCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="DeleteCmqQueueRequest"/></param>
        /// <returns><see cref="DeleteCmqQueueResponse"/></returns>
        public Task<DeleteCmqQueueResponse> DeleteCmqQueue(DeleteCmqQueueRequest req)
        {
            return InternalRequestAsync<DeleteCmqQueueResponse>(req, "DeleteCmqQueue");
        }

        /// <summary>
        /// This API is used to delete a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="DeleteCmqQueueRequest"/></param>
        /// <returns><see cref="DeleteCmqQueueResponse"/></returns>
        public DeleteCmqQueueResponse DeleteCmqQueueSync(DeleteCmqQueueRequest req)
        {
            return InternalRequestAsync<DeleteCmqQueueResponse>(req, "DeleteCmqQueue")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a CMQ subscription.
        /// </summary>
        /// <param name="req"><see cref="DeleteCmqSubscribeRequest"/></param>
        /// <returns><see cref="DeleteCmqSubscribeResponse"/></returns>
        public Task<DeleteCmqSubscribeResponse> DeleteCmqSubscribe(DeleteCmqSubscribeRequest req)
        {
            return InternalRequestAsync<DeleteCmqSubscribeResponse>(req, "DeleteCmqSubscribe");
        }

        /// <summary>
        /// This API is used to delete a CMQ subscription.
        /// </summary>
        /// <param name="req"><see cref="DeleteCmqSubscribeRequest"/></param>
        /// <returns><see cref="DeleteCmqSubscribeResponse"/></returns>
        public DeleteCmqSubscribeResponse DeleteCmqSubscribeSync(DeleteCmqSubscribeRequest req)
        {
            return InternalRequestAsync<DeleteCmqSubscribeResponse>(req, "DeleteCmqSubscribe")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="DeleteCmqTopicRequest"/></param>
        /// <returns><see cref="DeleteCmqTopicResponse"/></returns>
        public Task<DeleteCmqTopicResponse> DeleteCmqTopic(DeleteCmqTopicRequest req)
        {
            return InternalRequestAsync<DeleteCmqTopicResponse>(req, "DeleteCmqTopic");
        }

        /// <summary>
        /// This API is used to delete a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="DeleteCmqTopicRequest"/></param>
        /// <returns><see cref="DeleteCmqTopicResponse"/></returns>
        public DeleteCmqTopicResponse DeleteCmqTopicSync(DeleteCmqTopicRequest req)
        {
            return InternalRequestAsync<DeleteCmqTopicResponse>(req, "DeleteCmqTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete an environment role.
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentRolesResponse"/></returns>
        public Task<DeleteEnvironmentRolesResponse> DeleteEnvironmentRoles(DeleteEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentRolesResponse>(req, "DeleteEnvironmentRoles");
        }

        /// <summary>
        /// This API is used to delete an environment role.
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentRolesResponse"/></returns>
        public DeleteEnvironmentRolesResponse DeleteEnvironmentRolesSync(DeleteEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentRolesResponse>(req, "DeleteEnvironmentRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to batch delete namespaces under a tenant.
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentsRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentsResponse"/></returns>
        public Task<DeleteEnvironmentsResponse> DeleteEnvironments(DeleteEnvironmentsRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentsResponse>(req, "DeleteEnvironments");
        }

        /// <summary>
        /// This API is used to batch delete namespaces under a tenant.
        /// </summary>
        /// <param name="req"><see cref="DeleteEnvironmentsRequest"/></param>
        /// <returns><see cref="DeleteEnvironmentsResponse"/></returns>
        public DeleteEnvironmentsResponse DeleteEnvironmentsSync(DeleteEnvironmentsRequest req)
        {
            return InternalRequestAsync<DeleteEnvironmentsResponse>(req, "DeleteEnvironments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a professional cluster with prepayment via API calls.
        /// </summary>
        /// <param name="req"><see cref="DeleteProClusterRequest"/></param>
        /// <returns><see cref="DeleteProClusterResponse"/></returns>
        public Task<DeleteProClusterResponse> DeleteProCluster(DeleteProClusterRequest req)
        {
            return InternalRequestAsync<DeleteProClusterResponse>(req, "DeleteProCluster");
        }

        /// <summary>
        /// This API is used to delete a professional cluster with prepayment via API calls.
        /// </summary>
        /// <param name="req"><see cref="DeleteProClusterRequest"/></param>
        /// <returns><see cref="DeleteProClusterResponse"/></returns>
        public DeleteProClusterResponse DeleteProClusterSync(DeleteProClusterRequest req)
        {
            return InternalRequestAsync<DeleteProClusterResponse>(req, "DeleteProCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to unbind RabbitMQ routing relationships.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQBindingRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQBindingResponse"/></returns>
        public Task<DeleteRabbitMQBindingResponse> DeleteRabbitMQBinding(DeleteRabbitMQBindingRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQBindingResponse>(req, "DeleteRabbitMQBinding");
        }

        /// <summary>
        /// This API is used to unbind RabbitMQ routing relationships.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQBindingRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQBindingResponse"/></returns>
        public DeleteRabbitMQBindingResponse DeleteRabbitMQBindingSync(DeleteRabbitMQBindingRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQBindingResponse>(req, "DeleteRabbitMQBinding")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete RabbitMQ permissions.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQPermissionRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQPermissionResponse"/></returns>
        public Task<DeleteRabbitMQPermissionResponse> DeleteRabbitMQPermission(DeleteRabbitMQPermissionRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQPermissionResponse>(req, "DeleteRabbitMQPermission");
        }

        /// <summary>
        /// This API is used to delete RabbitMQ permissions.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQPermissionRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQPermissionResponse"/></returns>
        public DeleteRabbitMQPermissionResponse DeleteRabbitMQPermissionSync(DeleteRabbitMQPermissionRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQPermissionResponse>(req, "DeleteRabbitMQPermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a TDMQ for RabbitMQ user.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQUserRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQUserResponse"/></returns>
        public Task<DeleteRabbitMQUserResponse> DeleteRabbitMQUser(DeleteRabbitMQUserRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQUserResponse>(req, "DeleteRabbitMQUser");
        }

        /// <summary>
        /// This API is used to delete a TDMQ for RabbitMQ user.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQUserRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQUserResponse"/></returns>
        public DeleteRabbitMQUserResponse DeleteRabbitMQUserSync(DeleteRabbitMQUserRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQUserResponse>(req, "DeleteRabbitMQUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a RabbitMQ managed instance.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQVipInstanceRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQVipInstanceResponse"/></returns>
        public Task<DeleteRabbitMQVipInstanceResponse> DeleteRabbitMQVipInstance(DeleteRabbitMQVipInstanceRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQVipInstanceResponse>(req, "DeleteRabbitMQVipInstance");
        }

        /// <summary>
        /// This API is used to delete a RabbitMQ managed instance.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQVipInstanceRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQVipInstanceResponse"/></returns>
        public DeleteRabbitMQVipInstanceResponse DeleteRabbitMQVipInstanceSync(DeleteRabbitMQVipInstanceRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQVipInstanceResponse>(req, "DeleteRabbitMQVipInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a TDMQ for RabbitMQ vhost.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQVirtualHostResponse"/></returns>
        public Task<DeleteRabbitMQVirtualHostResponse> DeleteRabbitMQVirtualHost(DeleteRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQVirtualHostResponse>(req, "DeleteRabbitMQVirtualHost");
        }

        /// <summary>
        /// This API is used to delete a TDMQ for RabbitMQ vhost.
        /// </summary>
        /// <param name="req"><see cref="DeleteRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="DeleteRabbitMQVirtualHostResponse"/></returns>
        public DeleteRabbitMQVirtualHostResponse DeleteRabbitMQVirtualHostSync(DeleteRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<DeleteRabbitMQVirtualHostResponse>(req, "DeleteRabbitMQVirtualHost")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, refer to the API documentation [DeleteRocketMQVipInstance](https://www.tencentcloud.com/document/api/1179/95802?from_cn_redirect=1). For 5.x clusters, refer to [DeleteInstance](https://www.tencentcloud.com/document/product/1493/97867?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQClusterRequest"/></param>
        /// <returns><see cref="DeleteRocketMQClusterResponse"/></returns>
        public Task<DeleteRocketMQClusterResponse> DeleteRocketMQCluster(DeleteRocketMQClusterRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQClusterResponse>(req, "DeleteRocketMQCluster");
        }

        /// <summary>
        /// This API is used to delete a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, refer to the API documentation [DeleteRocketMQVipInstance](https://www.tencentcloud.com/document/api/1179/95802?from_cn_redirect=1). For 5.x clusters, refer to [DeleteInstance](https://www.tencentcloud.com/document/product/1493/97867?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQClusterRequest"/></param>
        /// <returns><see cref="DeleteRocketMQClusterResponse"/></returns>
        public DeleteRocketMQClusterResponse DeleteRocketMQClusterSync(DeleteRocketMQClusterRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQClusterResponse>(req, "DeleteRocketMQCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete role authorizations in batches.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteRole](https://www.tencentcloud.com/document/api/1493/98863?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DeleteRocketMQEnvironmentRolesResponse"/></returns>
        public Task<DeleteRocketMQEnvironmentRolesResponse> DeleteRocketMQEnvironmentRoles(DeleteRocketMQEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQEnvironmentRolesResponse>(req, "DeleteRocketMQEnvironmentRoles");
        }

        /// <summary>
        /// Delete role authorizations in batches.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteRole](https://www.tencentcloud.com/document/api/1493/98863?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DeleteRocketMQEnvironmentRolesResponse"/></returns>
        public DeleteRocketMQEnvironmentRolesResponse DeleteRocketMQEnvironmentRolesSync(DeleteRocketMQEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQEnvironmentRolesResponse>(req, "DeleteRocketMQEnvironmentRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteConsumerGroup](https://www.tencentcloud.com/document/api/1493/97942?from_cn_redirect=1) to delete the consumer group.
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQGroupRequest"/></param>
        /// <returns><see cref="DeleteRocketMQGroupResponse"/></returns>
        public Task<DeleteRocketMQGroupResponse> DeleteRocketMQGroup(DeleteRocketMQGroupRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQGroupResponse>(req, "DeleteRocketMQGroup");
        }

        /// <summary>
        /// This API is used to delete a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteConsumerGroup](https://www.tencentcloud.com/document/api/1493/97942?from_cn_redirect=1) to delete the consumer group.
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQGroupRequest"/></param>
        /// <returns><see cref="DeleteRocketMQGroupResponse"/></returns>
        public DeleteRocketMQGroupResponse DeleteRocketMQGroupSync(DeleteRocketMQGroupRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQGroupResponse>(req, "DeleteRocketMQGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a RocketMQ namespace.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQNamespaceRequest"/></param>
        /// <returns><see cref="DeleteRocketMQNamespaceResponse"/></returns>
        public Task<DeleteRocketMQNamespaceResponse> DeleteRocketMQNamespace(DeleteRocketMQNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQNamespaceResponse>(req, "DeleteRocketMQNamespace");
        }

        /// <summary>
        /// This API is used to delete a RocketMQ namespace.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQNamespaceRequest"/></param>
        /// <returns><see cref="DeleteRocketMQNamespaceResponse"/></returns>
        public DeleteRocketMQNamespaceResponse DeleteRocketMQNamespaceSync(DeleteRocketMQNamespaceRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQNamespaceResponse>(req, "DeleteRocketMQNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete roles in batches.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteRole](https://www.tencentcloud.com/document/api/1493/98863?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQRolesRequest"/></param>
        /// <returns><see cref="DeleteRocketMQRolesResponse"/></returns>
        public Task<DeleteRocketMQRolesResponse> DeleteRocketMQRoles(DeleteRocketMQRolesRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQRolesResponse>(req, "DeleteRocketMQRoles");
        }

        /// <summary>
        /// Delete roles in batches.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteRole](https://www.tencentcloud.com/document/api/1493/98863?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQRolesRequest"/></param>
        /// <returns><see cref="DeleteRocketMQRolesResponse"/></returns>
        public DeleteRocketMQRolesResponse DeleteRocketMQRolesSync(DeleteRocketMQRolesRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQRolesResponse>(req, "DeleteRocketMQRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Delete a RocketMQ topic.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteTopic](https://www.tencentcloud.com/document/api/1493/97946?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQTopicRequest"/></param>
        /// <returns><see cref="DeleteRocketMQTopicResponse"/></returns>
        public Task<DeleteRocketMQTopicResponse> DeleteRocketMQTopic(DeleteRocketMQTopicRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQTopicResponse>(req, "DeleteRocketMQTopic");
        }

        /// <summary>
        /// Delete a RocketMQ topic.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteTopic](https://www.tencentcloud.com/document/api/1493/97946?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQTopicRequest"/></param>
        /// <returns><see cref="DeleteRocketMQTopicResponse"/></returns>
        public DeleteRocketMQTopicResponse DeleteRocketMQTopicSync(DeleteRocketMQTopicRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQTopicResponse>(req, "DeleteRocketMQTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a RocketMQ dedicated or generic cluster.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteInstance](https://www.tencentcloud.com/document/api/1493/97867?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQVipInstanceRequest"/></param>
        /// <returns><see cref="DeleteRocketMQVipInstanceResponse"/></returns>
        public Task<DeleteRocketMQVipInstanceResponse> DeleteRocketMQVipInstance(DeleteRocketMQVipInstanceRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQVipInstanceResponse>(req, "DeleteRocketMQVipInstance");
        }

        /// <summary>
        /// This API is used to delete a RocketMQ dedicated or generic cluster.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DeleteInstance](https://www.tencentcloud.com/document/api/1493/97867?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DeleteRocketMQVipInstanceRequest"/></param>
        /// <returns><see cref="DeleteRocketMQVipInstanceResponse"/></returns>
        public DeleteRocketMQVipInstanceResponse DeleteRocketMQVipInstanceSync(DeleteRocketMQVipInstanceRequest req)
        {
            return InternalRequestAsync<DeleteRocketMQVipInstanceResponse>(req, "DeleteRocketMQVipInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete one or multiple roles.
        /// </summary>
        /// <param name="req"><see cref="DeleteRolesRequest"/></param>
        /// <returns><see cref="DeleteRolesResponse"/></returns>
        public Task<DeleteRolesResponse> DeleteRoles(DeleteRolesRequest req)
        {
            return InternalRequestAsync<DeleteRolesResponse>(req, "DeleteRoles");
        }

        /// <summary>
        /// This API is used to delete one or multiple roles.
        /// </summary>
        /// <param name="req"><see cref="DeleteRolesRequest"/></param>
        /// <returns><see cref="DeleteRolesResponse"/></returns>
        public DeleteRolesResponse DeleteRolesSync(DeleteRolesRequest req)
        {
            return InternalRequestAsync<DeleteRolesResponse>(req, "DeleteRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to delete a subscription.
        /// </summary>
        /// <param name="req"><see cref="DeleteSubscriptionsRequest"/></param>
        /// <returns><see cref="DeleteSubscriptionsResponse"/></returns>
        public Task<DeleteSubscriptionsResponse> DeleteSubscriptions(DeleteSubscriptionsRequest req)
        {
            return InternalRequestAsync<DeleteSubscriptionsResponse>(req, "DeleteSubscriptions");
        }

        /// <summary>
        /// This API is used to delete a subscription.
        /// </summary>
        /// <param name="req"><see cref="DeleteSubscriptionsRequest"/></param>
        /// <returns><see cref="DeleteSubscriptionsResponse"/></returns>
        public DeleteSubscriptionsResponse DeleteSubscriptionsSync(DeleteSubscriptionsRequest req)
        {
            return InternalRequestAsync<DeleteSubscriptionsResponse>(req, "DeleteSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to batch delete topics.
        /// </summary>
        /// <param name="req"><see cref="DeleteTopicsRequest"/></param>
        /// <returns><see cref="DeleteTopicsResponse"/></returns>
        public Task<DeleteTopicsResponse> DeleteTopics(DeleteTopicsRequest req)
        {
            return InternalRequestAsync<DeleteTopicsResponse>(req, "DeleteTopics");
        }

        /// <summary>
        /// This API is used to batch delete topics.
        /// </summary>
        /// <param name="req"><see cref="DeleteTopicsRequest"/></param>
        /// <returns><see cref="DeleteTopicsResponse"/></returns>
        public DeleteTopicsResponse DeleteTopicsSync(DeleteTopicsRequest req)
        {
            return InternalRequestAsync<DeleteTopicsResponse>(req, "DeleteTopics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the list of dedicated clusters bound to a user.
        /// </summary>
        /// <param name="req"><see cref="DescribeBindClustersRequest"/></param>
        /// <returns><see cref="DescribeBindClustersResponse"/></returns>
        public Task<DescribeBindClustersResponse> DescribeBindClusters(DescribeBindClustersRequest req)
        {
            return InternalRequestAsync<DescribeBindClustersResponse>(req, "DescribeBindClusters");
        }

        /// <summary>
        /// This API is used to get the list of dedicated clusters bound to a user.
        /// </summary>
        /// <param name="req"><see cref="DescribeBindClustersRequest"/></param>
        /// <returns><see cref="DescribeBindClustersResponse"/></returns>
        public DescribeBindClustersResponse DescribeBindClustersSync(DescribeBindClustersRequest req)
        {
            return InternalRequestAsync<DescribeBindClustersResponse>(req, "DescribeBindClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the tenant-VPC binding relationship.
        /// </summary>
        /// <param name="req"><see cref="DescribeBindVpcsRequest"/></param>
        /// <returns><see cref="DescribeBindVpcsResponse"/></returns>
        public Task<DescribeBindVpcsResponse> DescribeBindVpcs(DescribeBindVpcsRequest req)
        {
            return InternalRequestAsync<DescribeBindVpcsResponse>(req, "DescribeBindVpcs");
        }

        /// <summary>
        /// This API is used to get the tenant-VPC binding relationship.
        /// </summary>
        /// <param name="req"><see cref="DescribeBindVpcsRequest"/></param>
        /// <returns><see cref="DescribeBindVpcsResponse"/></returns>
        public DescribeBindVpcsResponse DescribeBindVpcsSync(DescribeBindVpcsRequest req)
        {
            return InternalRequestAsync<DescribeBindVpcsResponse>(req, "DescribeBindVpcs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the details of a cluster.
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeClusterDetailResponse"/></returns>
        public Task<DescribeClusterDetailResponse> DescribeClusterDetail(DescribeClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeClusterDetailResponse>(req, "DescribeClusterDetail");
        }

        /// <summary>
        /// This API is used to get the details of a cluster.
        /// </summary>
        /// <param name="req"><see cref="DescribeClusterDetailRequest"/></param>
        /// <returns><see cref="DescribeClusterDetailResponse"/></returns>
        public DescribeClusterDetailResponse DescribeClusterDetailSync(DescribeClusterDetailRequest req)
        {
            return InternalRequestAsync<DescribeClusterDetailResponse>(req, "DescribeClusterDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the list of clusters.
        /// </summary>
        /// <param name="req"><see cref="DescribeClustersRequest"/></param>
        /// <returns><see cref="DescribeClustersResponse"/></returns>
        public Task<DescribeClustersResponse> DescribeClusters(DescribeClustersRequest req)
        {
            return InternalRequestAsync<DescribeClustersResponse>(req, "DescribeClusters");
        }

        /// <summary>
        /// This API is used to get the list of clusters.
        /// </summary>
        /// <param name="req"><see cref="DescribeClustersRequest"/></param>
        /// <returns><see cref="DescribeClustersResponse"/></returns>
        public DescribeClustersResponse DescribeClustersSync(DescribeClustersRequest req)
        {
            return InternalRequestAsync<DescribeClustersResponse>(req, "DescribeClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqQueueDetailRequest"/></param>
        /// <returns><see cref="DescribeCmqQueueDetailResponse"/></returns>
        public Task<DescribeCmqQueueDetailResponse> DescribeCmqQueueDetail(DescribeCmqQueueDetailRequest req)
        {
            return InternalRequestAsync<DescribeCmqQueueDetailResponse>(req, "DescribeCmqQueueDetail");
        }

        /// <summary>
        /// This API is used to query the details of a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqQueueDetailRequest"/></param>
        /// <returns><see cref="DescribeCmqQueueDetailResponse"/></returns>
        public DescribeCmqQueueDetailResponse DescribeCmqQueueDetailSync(DescribeCmqQueueDetailRequest req)
        {
            return InternalRequestAsync<DescribeCmqQueueDetailResponse>(req, "DescribeCmqQueueDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query all CMQ queues.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqQueuesRequest"/></param>
        /// <returns><see cref="DescribeCmqQueuesResponse"/></returns>
        public Task<DescribeCmqQueuesResponse> DescribeCmqQueues(DescribeCmqQueuesRequest req)
        {
            return InternalRequestAsync<DescribeCmqQueuesResponse>(req, "DescribeCmqQueues");
        }

        /// <summary>
        /// This API is used to query all CMQ queues.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqQueuesRequest"/></param>
        /// <returns><see cref="DescribeCmqQueuesResponse"/></returns>
        public DescribeCmqQueuesResponse DescribeCmqQueuesSync(DescribeCmqQueuesRequest req)
        {
            return InternalRequestAsync<DescribeCmqQueuesResponse>(req, "DescribeCmqQueues")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the CMQ subscription details.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqSubscriptionDetailRequest"/></param>
        /// <returns><see cref="DescribeCmqSubscriptionDetailResponse"/></returns>
        public Task<DescribeCmqSubscriptionDetailResponse> DescribeCmqSubscriptionDetail(DescribeCmqSubscriptionDetailRequest req)
        {
            return InternalRequestAsync<DescribeCmqSubscriptionDetailResponse>(req, "DescribeCmqSubscriptionDetail");
        }

        /// <summary>
        /// This API is used to query the CMQ subscription details.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqSubscriptionDetailRequest"/></param>
        /// <returns><see cref="DescribeCmqSubscriptionDetailResponse"/></returns>
        public DescribeCmqSubscriptionDetailResponse DescribeCmqSubscriptionDetailSync(DescribeCmqSubscriptionDetailRequest req)
        {
            return InternalRequestAsync<DescribeCmqSubscriptionDetailResponse>(req, "DescribeCmqSubscriptionDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqTopicDetailRequest"/></param>
        /// <returns><see cref="DescribeCmqTopicDetailResponse"/></returns>
        public Task<DescribeCmqTopicDetailResponse> DescribeCmqTopicDetail(DescribeCmqTopicDetailRequest req)
        {
            return InternalRequestAsync<DescribeCmqTopicDetailResponse>(req, "DescribeCmqTopicDetail");
        }

        /// <summary>
        /// This API is used to query the details of a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqTopicDetailRequest"/></param>
        /// <returns><see cref="DescribeCmqTopicDetailResponse"/></returns>
        public DescribeCmqTopicDetailResponse DescribeCmqTopicDetailSync(DescribeCmqTopicDetailRequest req)
        {
            return InternalRequestAsync<DescribeCmqTopicDetailResponse>(req, "DescribeCmqTopicDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to enumerate all CMQ topics.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqTopicsRequest"/></param>
        /// <returns><see cref="DescribeCmqTopicsResponse"/></returns>
        public Task<DescribeCmqTopicsResponse> DescribeCmqTopics(DescribeCmqTopicsRequest req)
        {
            return InternalRequestAsync<DescribeCmqTopicsResponse>(req, "DescribeCmqTopics");
        }

        /// <summary>
        /// This API is used to enumerate all CMQ topics.
        /// </summary>
        /// <param name="req"><see cref="DescribeCmqTopicsRequest"/></param>
        /// <returns><see cref="DescribeCmqTopicsResponse"/></returns>
        public DescribeCmqTopicsResponse DescribeCmqTopicsSync(DescribeCmqTopicsRequest req)
        {
            return InternalRequestAsync<DescribeCmqTopicsResponse>(req, "DescribeCmqTopics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the attributes of the specified namespace.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentAttributesRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentAttributesResponse"/></returns>
        public Task<DescribeEnvironmentAttributesResponse> DescribeEnvironmentAttributes(DescribeEnvironmentAttributesRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentAttributesResponse>(req, "DescribeEnvironmentAttributes");
        }

        /// <summary>
        /// This API is used to get the attributes of the specified namespace.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentAttributesRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentAttributesResponse"/></returns>
        public DescribeEnvironmentAttributesResponse DescribeEnvironmentAttributesSync(DescribeEnvironmentAttributesRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentAttributesResponse>(req, "DescribeEnvironmentAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the list of namespace roles.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentRolesResponse"/></returns>
        public Task<DescribeEnvironmentRolesResponse> DescribeEnvironmentRoles(DescribeEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentRolesResponse>(req, "DescribeEnvironmentRoles");
        }

        /// <summary>
        /// This API is used to get the list of namespace roles.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentRolesResponse"/></returns>
        public DescribeEnvironmentRolesResponse DescribeEnvironmentRolesSync(DescribeEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentRolesResponse>(req, "DescribeEnvironmentRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the list of namespaces under a tenant.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public Task<DescribeEnvironmentsResponse> DescribeEnvironments(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments");
        }

        /// <summary>
        /// This API is used to get the list of namespaces under a tenant.
        /// </summary>
        /// <param name="req"><see cref="DescribeEnvironmentsRequest"/></param>
        /// <returns><see cref="DescribeEnvironmentsResponse"/></returns>
        public DescribeEnvironmentsResponse DescribeEnvironmentsSync(DescribeEnvironmentsRequest req)
        {
            return InternalRequestAsync<DescribeEnvironmentsResponse>(req, "DescribeEnvironments")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Queries message trajectory
        /// </summary>
        /// <param name="req"><see cref="DescribeMqMsgTraceRequest"/></param>
        /// <returns><see cref="DescribeMqMsgTraceResponse"/></returns>
        public Task<DescribeMqMsgTraceResponse> DescribeMqMsgTrace(DescribeMqMsgTraceRequest req)
        {
            return InternalRequestAsync<DescribeMqMsgTraceResponse>(req, "DescribeMqMsgTrace");
        }

        /// <summary>
        /// Queries message trajectory
        /// </summary>
        /// <param name="req"><see cref="DescribeMqMsgTraceRequest"/></param>
        /// <returns><see cref="DescribeMqMsgTraceResponse"/></returns>
        public DescribeMqMsgTraceResponse DescribeMqMsgTraceSync(DescribeMqMsgTraceRequest req)
        {
            return InternalRequestAsync<DescribeMqMsgTraceResponse>(req, "DescribeMqMsgTrace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get message details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMsgRequest"/></param>
        /// <returns><see cref="DescribeMsgResponse"/></returns>
        public Task<DescribeMsgResponse> DescribeMsg(DescribeMsgRequest req)
        {
            return InternalRequestAsync<DescribeMsgResponse>(req, "DescribeMsg");
        }

        /// <summary>
        /// This API is used to get message details.
        /// </summary>
        /// <param name="req"><see cref="DescribeMsgRequest"/></param>
        /// <returns><see cref="DescribeMsgResponse"/></returns>
        public DescribeMsgResponse DescribeMsgSync(DescribeMsgRequest req)
        {
            return InternalRequestAsync<DescribeMsgResponse>(req, "DescribeMsg")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the message trace of a single message
        /// </summary>
        /// <param name="req"><see cref="DescribeMsgTraceRequest"/></param>
        /// <returns><see cref="DescribeMsgTraceResponse"/></returns>
        public Task<DescribeMsgTraceResponse> DescribeMsgTrace(DescribeMsgTraceRequest req)
        {
            return InternalRequestAsync<DescribeMsgTraceResponse>(req, "DescribeMsgTrace");
        }

        /// <summary>
        /// Query the message trace of a single message
        /// </summary>
        /// <param name="req"><see cref="DescribeMsgTraceRequest"/></param>
        /// <returns><see cref="DescribeMsgTraceResponse"/></returns>
        public DescribeMsgTraceResponse DescribeMsgTraceSync(DescribeMsgTraceRequest req)
        {
            return InternalRequestAsync<DescribeMsgTraceResponse>(req, "DescribeMsgTrace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain message production overview information.
        /// </summary>
        /// <param name="req"><see cref="DescribePublisherSummaryRequest"/></param>
        /// <returns><see cref="DescribePublisherSummaryResponse"/></returns>
        public Task<DescribePublisherSummaryResponse> DescribePublisherSummary(DescribePublisherSummaryRequest req)
        {
            return InternalRequestAsync<DescribePublisherSummaryResponse>(req, "DescribePublisherSummary");
        }

        /// <summary>
        /// This API is used to obtain message production overview information.
        /// </summary>
        /// <param name="req"><see cref="DescribePublisherSummaryRequest"/></param>
        /// <returns><see cref="DescribePublisherSummaryResponse"/></returns>
        public DescribePublisherSummaryResponse DescribePublisherSummarySync(DescribePublisherSummaryRequest req)
        {
            return InternalRequestAsync<DescribePublisherSummaryResponse>(req, "DescribePublisherSummary")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the list of producer information.
        /// </summary>
        /// <param name="req"><see cref="DescribePublishersRequest"/></param>
        /// <returns><see cref="DescribePublishersResponse"/></returns>
        public Task<DescribePublishersResponse> DescribePublishers(DescribePublishersRequest req)
        {
            return InternalRequestAsync<DescribePublishersResponse>(req, "DescribePublishers");
        }

        /// <summary>
        /// This API is used to obtain the list of producer information.
        /// </summary>
        /// <param name="req"><see cref="DescribePublishersRequest"/></param>
        /// <returns><see cref="DescribePublishersResponse"/></returns>
        public DescribePublishersResponse DescribePublishersSync(DescribePublishersRequest req)
        {
            return InternalRequestAsync<DescribePublishersResponse>(req, "DescribePublishers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain the information of a TDMQ for Pulsar pro cluster instance.
        /// </summary>
        /// <param name="req"><see cref="DescribePulsarProInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribePulsarProInstanceDetailResponse"/></returns>
        public Task<DescribePulsarProInstanceDetailResponse> DescribePulsarProInstanceDetail(DescribePulsarProInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribePulsarProInstanceDetailResponse>(req, "DescribePulsarProInstanceDetail");
        }

        /// <summary>
        /// This API is used to obtain the information of a TDMQ for Pulsar pro cluster instance.
        /// </summary>
        /// <param name="req"><see cref="DescribePulsarProInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribePulsarProInstanceDetailResponse"/></returns>
        public DescribePulsarProInstanceDetailResponse DescribePulsarProInstanceDetailSync(DescribePulsarProInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribePulsarProInstanceDetailResponse>(req, "DescribePulsarProInstanceDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of the purchased TDMQ for Pulsar pro instances.
        /// </summary>
        /// <param name="req"><see cref="DescribePulsarProInstancesRequest"/></param>
        /// <returns><see cref="DescribePulsarProInstancesResponse"/></returns>
        public Task<DescribePulsarProInstancesResponse> DescribePulsarProInstances(DescribePulsarProInstancesRequest req)
        {
            return InternalRequestAsync<DescribePulsarProInstancesResponse>(req, "DescribePulsarProInstances");
        }

        /// <summary>
        /// This API is used to query the list of the purchased TDMQ for Pulsar pro instances.
        /// </summary>
        /// <param name="req"><see cref="DescribePulsarProInstancesRequest"/></param>
        /// <returns><see cref="DescribePulsarProInstancesResponse"/></returns>
        public DescribePulsarProInstancesResponse DescribePulsarProInstancesSync(DescribePulsarProInstancesRequest req)
        {
            return InternalRequestAsync<DescribePulsarProInstancesResponse>(req, "DescribePulsarProInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of RabbitMQ route relations.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQBindingsRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQBindingsResponse"/></returns>
        public Task<DescribeRabbitMQBindingsResponse> DescribeRabbitMQBindings(DescribeRabbitMQBindingsRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQBindingsResponse>(req, "DescribeRabbitMQBindings");
        }

        /// <summary>
        /// This API is used to query the list of RabbitMQ route relations.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQBindingsRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQBindingsResponse"/></returns>
        public DescribeRabbitMQBindingsResponse DescribeRabbitMQBindingsSync(DescribeRabbitMQBindingsRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQBindingsResponse>(req, "DescribeRabbitMQBindings")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ exchanges.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQExchangesRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQExchangesResponse"/></returns>
        public Task<DescribeRabbitMQExchangesResponse> DescribeRabbitMQExchanges(DescribeRabbitMQExchangesRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQExchangesResponse>(req, "DescribeRabbitMQExchanges");
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ exchanges.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQExchangesRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQExchangesResponse"/></returns>
        public DescribeRabbitMQExchangesResponse DescribeRabbitMQExchangesSync(DescribeRabbitMQExchangesRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQExchangesResponse>(req, "DescribeRabbitMQExchanges")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the RabbitMQ managed node list.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQNodeListRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQNodeListResponse"/></returns>
        public Task<DescribeRabbitMQNodeListResponse> DescribeRabbitMQNodeList(DescribeRabbitMQNodeListRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQNodeListResponse>(req, "DescribeRabbitMQNodeList");
        }

        /// <summary>
        /// This API is used to query the RabbitMQ managed node list.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQNodeListRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQNodeListResponse"/></returns>
        public DescribeRabbitMQNodeListResponse DescribeRabbitMQNodeListSync(DescribeRabbitMQNodeListRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQNodeListResponse>(req, "DescribeRabbitMQNodeList")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ permissions.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQPermissionRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQPermissionResponse"/></returns>
        public Task<DescribeRabbitMQPermissionResponse> DescribeRabbitMQPermission(DescribeRabbitMQPermissionRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQPermissionResponse>(req, "DescribeRabbitMQPermission");
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ permissions.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQPermissionRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQPermissionResponse"/></returns>
        public DescribeRabbitMQPermissionResponse DescribeRabbitMQPermissionSync(DescribeRabbitMQPermissionRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQPermissionResponse>(req, "DescribeRabbitMQPermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the details of RabbitMQ queues.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQQueueDetailRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQQueueDetailResponse"/></returns>
        public Task<DescribeRabbitMQQueueDetailResponse> DescribeRabbitMQQueueDetail(DescribeRabbitMQQueueDetailRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQQueueDetailResponse>(req, "DescribeRabbitMQQueueDetail");
        }

        /// <summary>
        /// This API is used to query the details of RabbitMQ queues.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQQueueDetailRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQQueueDetailResponse"/></returns>
        public DescribeRabbitMQQueueDetailResponse DescribeRabbitMQQueueDetailSync(DescribeRabbitMQQueueDetailRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQQueueDetailResponse>(req, "DescribeRabbitMQQueueDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ queues.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQQueuesRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQQueuesResponse"/></returns>
        public Task<DescribeRabbitMQQueuesResponse> DescribeRabbitMQQueues(DescribeRabbitMQQueuesRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQQueuesResponse>(req, "DescribeRabbitMQQueues");
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ queues.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQQueuesRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQQueuesResponse"/></returns>
        public DescribeRabbitMQQueuesResponse DescribeRabbitMQQueuesSync(DescribeRabbitMQQueuesRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQQueuesResponse>(req, "DescribeRabbitMQQueues")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ users.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQUserRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQUserResponse"/></returns>
        public Task<DescribeRabbitMQUserResponse> DescribeRabbitMQUser(DescribeRabbitMQUserRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQUserResponse>(req, "DescribeRabbitMQUser");
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ users.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQUserRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQUserResponse"/></returns>
        public DescribeRabbitMQUserResponse DescribeRabbitMQUserSync(DescribeRabbitMQUserRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQUserResponse>(req, "DescribeRabbitMQUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain information about one RabbitMQ managed instance.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQVipInstanceRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQVipInstanceResponse"/></returns>
        public Task<DescribeRabbitMQVipInstanceResponse> DescribeRabbitMQVipInstance(DescribeRabbitMQVipInstanceRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQVipInstanceResponse>(req, "DescribeRabbitMQVipInstance");
        }

        /// <summary>
        /// This API is used to obtain information about one RabbitMQ managed instance.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQVipInstanceRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQVipInstanceResponse"/></returns>
        public DescribeRabbitMQVipInstanceResponse DescribeRabbitMQVipInstanceSync(DescribeRabbitMQVipInstanceRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQVipInstanceResponse>(req, "DescribeRabbitMQVipInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the RabbitMQ managed instance list of user purchases.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQVipInstancesRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQVipInstancesResponse"/></returns>
        public Task<DescribeRabbitMQVipInstancesResponse> DescribeRabbitMQVipInstances(DescribeRabbitMQVipInstancesRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQVipInstancesResponse>(req, "DescribeRabbitMQVipInstances");
        }

        /// <summary>
        /// This API is used to query the RabbitMQ managed instance list of user purchases.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQVipInstancesRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQVipInstancesResponse"/></returns>
        public DescribeRabbitMQVipInstancesResponse DescribeRabbitMQVipInstancesSync(DescribeRabbitMQVipInstancesRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQVipInstancesResponse>(req, "DescribeRabbitMQVipInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ vhosts.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQVirtualHostResponse"/></returns>
        public Task<DescribeRabbitMQVirtualHostResponse> DescribeRabbitMQVirtualHost(DescribeRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQVirtualHostResponse>(req, "DescribeRabbitMQVirtualHost");
        }

        /// <summary>
        /// This API is used to query the list of TDMQ for RabbitMQ vhosts.
        /// </summary>
        /// <param name="req"><see cref="DescribeRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="DescribeRabbitMQVirtualHostResponse"/></returns>
        public DescribeRabbitMQVirtualHostResponse DescribeRabbitMQVirtualHostSync(DescribeRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<DescribeRabbitMQVirtualHostResponse>(req, "DescribeRabbitMQVirtualHost")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query RocketMQ virtual cluster information.
        /// Current API applicable clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, see the REST API documentation for querying cluster information at [DescribeRocketMQVipInstanceDetail](https://www.tencentcloud.com/document/api/1179/86725?from_cn_redirect=1). For 5.x clusters, see the REST API documentation for querying cluster information at [DescribeInstance](https://www.tencentcloud.com/document/api/1493/97866?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQClusterRequest"/></param>
        /// <returns><see cref="DescribeRocketMQClusterResponse"/></returns>
        public Task<DescribeRocketMQClusterResponse> DescribeRocketMQCluster(DescribeRocketMQClusterRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQClusterResponse>(req, "DescribeRocketMQCluster");
        }

        /// <summary>
        /// Query RocketMQ virtual cluster information.
        /// Current API applicable clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, see the REST API documentation for querying cluster information at [DescribeRocketMQVipInstanceDetail](https://www.tencentcloud.com/document/api/1179/86725?from_cn_redirect=1). For 5.x clusters, see the REST API documentation for querying cluster information at [DescribeInstance](https://www.tencentcloud.com/document/api/1493/97866?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQClusterRequest"/></param>
        /// <returns><see cref="DescribeRocketMQClusterResponse"/></returns>
        public DescribeRocketMQClusterResponse DescribeRocketMQClusterSync(DescribeRocketMQClusterRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQClusterResponse>(req, "DescribeRocketMQCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the RocketMQ virtual cluster list.
        /// This API is applicable to clusters: 4.x virtual cluster. For querying 5.x cluster list, see List API Documentation [DescribeInstanceList](https://www.tencentcloud.com/document/api/1493/96028?from_cn_redirect=1), or use [DescribeFusionInstanceList](https://www.tencentcloud.com/document/api/1493/106745?from_cn_redirect=1) applicable to all cluster types.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQClustersRequest"/></param>
        /// <returns><see cref="DescribeRocketMQClustersResponse"/></returns>
        public Task<DescribeRocketMQClustersResponse> DescribeRocketMQClusters(DescribeRocketMQClustersRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQClustersResponse>(req, "DescribeRocketMQClusters");
        }

        /// <summary>
        /// Query the RocketMQ virtual cluster list.
        /// This API is applicable to clusters: 4.x virtual cluster. For querying 5.x cluster list, see List API Documentation [DescribeInstanceList](https://www.tencentcloud.com/document/api/1493/96028?from_cn_redirect=1), or use [DescribeFusionInstanceList](https://www.tencentcloud.com/document/api/1493/106745?from_cn_redirect=1) applicable to all cluster types.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQClustersRequest"/></param>
        /// <returns><see cref="DescribeRocketMQClustersResponse"/></returns>
        public DescribeRocketMQClustersResponse DescribeRocketMQClustersSync(DescribeRocketMQClustersRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQClustersResponse>(req, "DescribeRocketMQClusters")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query a role-based license list.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the List API Documentation [DescribeRoleList](https://www.tencentcloud.com/document/api/1493/98862?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQEnvironmentRolesResponse"/></returns>
        public Task<DescribeRocketMQEnvironmentRolesResponse> DescribeRocketMQEnvironmentRoles(DescribeRocketMQEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQEnvironmentRolesResponse>(req, "DescribeRocketMQEnvironmentRoles");
        }

        /// <summary>
        /// Query a role-based license list.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the List API Documentation [DescribeRoleList](https://www.tencentcloud.com/document/api/1493/98862?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQEnvironmentRolesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQEnvironmentRolesResponse"/></returns>
        public DescribeRocketMQEnvironmentRolesResponse DescribeRocketMQEnvironmentRolesSync(DescribeRocketMQEnvironmentRolesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQEnvironmentRolesResponse>(req, "DescribeRocketMQEnvironmentRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the sales specification of a generic cluster.
        /// This API is applicable to clusters: 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeProductSKUs](https://www.tencentcloud.com/document/api/1493/107676?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQGeneralSKUsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQGeneralSKUsResponse"/></returns>
        public Task<DescribeRocketMQGeneralSKUsResponse> DescribeRocketMQGeneralSKUs(DescribeRocketMQGeneralSKUsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQGeneralSKUsResponse>(req, "DescribeRocketMQGeneralSKUs");
        }

        /// <summary>
        /// Query the sales specification of a generic cluster.
        /// This API is applicable to clusters: 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeProductSKUs](https://www.tencentcloud.com/document/api/1493/107676?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQGeneralSKUsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQGeneralSKUsResponse"/></returns>
        public DescribeRocketMQGeneralSKUsResponse DescribeRocketMQGeneralSKUsSync(DescribeRocketMQGeneralSKUsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQGeneralSKUsResponse>(req, "DescribeRocketMQGeneralSKUs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the RocketMQ consumer group list.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeConsumerGroupList](https://www.tencentcloud.com/document/api/1493/101535?from_cn_redirect=1) to query the consumption group list.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQGroupsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQGroupsResponse"/></returns>
        public Task<DescribeRocketMQGroupsResponse> DescribeRocketMQGroups(DescribeRocketMQGroupsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQGroupsResponse>(req, "DescribeRocketMQGroups");
        }

        /// <summary>
        /// Query the RocketMQ consumer group list.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeConsumerGroupList](https://www.tencentcloud.com/document/api/1493/101535?from_cn_redirect=1) to query the consumption group list.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQGroupsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQGroupsResponse"/></returns>
        public DescribeRocketMQGroupsResponse DescribeRocketMQGroupsSync(DescribeRocketMQGroupsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQGroupsResponse>(req, "DescribeRocketMQGroups")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query RocketMQ message details.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the REST API documentation for query message details at [DescribeMessage](https://www.tencentcloud.com/document/api/1493/114594?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQMsgRequest"/></param>
        /// <returns><see cref="DescribeRocketMQMsgResponse"/></returns>
        public Task<DescribeRocketMQMsgResponse> DescribeRocketMQMsg(DescribeRocketMQMsgRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQMsgResponse>(req, "DescribeRocketMQMsg");
        }

        /// <summary>
        /// Query RocketMQ message details.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the REST API documentation for query message details at [DescribeMessage](https://www.tencentcloud.com/document/api/1493/114594?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQMsgRequest"/></param>
        /// <returns><see cref="DescribeRocketMQMsgResponse"/></returns>
        public DescribeRocketMQMsgResponse DescribeRocketMQMsgSync(DescribeRocketMQMsgRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQMsgResponse>(req, "DescribeRocketMQMsg")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query message trajectory.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the REST API documentation for query message trajectory at [DescribeMessageTrace](https://www.tencentcloud.com/document/api/1493/114302?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQMsgTraceRequest"/></param>
        /// <returns><see cref="DescribeRocketMQMsgTraceResponse"/></returns>
        public Task<DescribeRocketMQMsgTraceResponse> DescribeRocketMQMsgTrace(DescribeRocketMQMsgTraceRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQMsgTraceResponse>(req, "DescribeRocketMQMsgTrace");
        }

        /// <summary>
        /// Query message trajectory.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the REST API documentation for query message trajectory at [DescribeMessageTrace](https://www.tencentcloud.com/document/api/1493/114302?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQMsgTraceRequest"/></param>
        /// <returns><see cref="DescribeRocketMQMsgTraceResponse"/></returns>
        public DescribeRocketMQMsgTraceResponse DescribeRocketMQMsgTraceSync(DescribeRocketMQMsgTraceRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQMsgTraceResponse>(req, "DescribeRocketMQMsgTrace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the RocketMQ namespace list.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQNamespacesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQNamespacesResponse"/></returns>
        public Task<DescribeRocketMQNamespacesResponse> DescribeRocketMQNamespaces(DescribeRocketMQNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQNamespacesResponse>(req, "DescribeRocketMQNamespaces");
        }

        /// <summary>
        /// Query the RocketMQ namespace list.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQNamespacesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQNamespacesResponse"/></returns>
        public DescribeRocketMQNamespacesResponse DescribeRocketMQNamespacesSync(DescribeRocketMQNamespacesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQNamespacesResponse>(req, "DescribeRocketMQNamespaces")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the producer client list under a specified topic in RocketMQ.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the List API Documentation [DescribeProducerList](https://www.tencentcloud.com/document/api/1493/122548?from_cn_redirect=1) for producer clients.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQProducersRequest"/></param>
        /// <returns><see cref="DescribeRocketMQProducersResponse"/></returns>
        public Task<DescribeRocketMQProducersResponse> DescribeRocketMQProducers(DescribeRocketMQProducersRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQProducersResponse>(req, "DescribeRocketMQProducers");
        }

        /// <summary>
        /// This API is used to query the producer client list under a specified topic in RocketMQ.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the List API Documentation [DescribeProducerList](https://www.tencentcloud.com/document/api/1493/122548?from_cn_redirect=1) for producer clients.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQProducersRequest"/></param>
        /// <returns><see cref="DescribeRocketMQProducersResponse"/></returns>
        public DescribeRocketMQProducersResponse DescribeRocketMQProducersSync(DescribeRocketMQProducersRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQProducersResponse>(req, "DescribeRocketMQProducers")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query public network metric monitoring data. Currently only support inbound bandwidth and outbound bandwidth metrics for Client to LB.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. 5.x clusters are not supported yet.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQPublicAccessMonitorDataRequest"/></param>
        /// <returns><see cref="DescribeRocketMQPublicAccessMonitorDataResponse"/></returns>
        public Task<DescribeRocketMQPublicAccessMonitorDataResponse> DescribeRocketMQPublicAccessMonitorData(DescribeRocketMQPublicAccessMonitorDataRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQPublicAccessMonitorDataResponse>(req, "DescribeRocketMQPublicAccessMonitorData");
        }

        /// <summary>
        /// Query public network metric monitoring data. Currently only support inbound bandwidth and outbound bandwidth metrics for Client to LB.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. 5.x clusters are not supported yet.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQPublicAccessMonitorDataRequest"/></param>
        /// <returns><see cref="DescribeRocketMQPublicAccessMonitorDataResponse"/></returns>
        public DescribeRocketMQPublicAccessMonitorDataResponse DescribeRocketMQPublicAccessMonitorDataSync(DescribeRocketMQPublicAccessMonitorDataRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQPublicAccessMonitorDataResponse>(req, "DescribeRocketMQPublicAccessMonitorData")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the public network access point information of a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For public network access point information of 5.x clusters, refer to the API Documentation [DescribeInstance](https://www.tencentcloud.com/document/api/1493/97866?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQPublicAccessPointRequest"/></param>
        /// <returns><see cref="DescribeRocketMQPublicAccessPointResponse"/></returns>
        public Task<DescribeRocketMQPublicAccessPointResponse> DescribeRocketMQPublicAccessPoint(DescribeRocketMQPublicAccessPointRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQPublicAccessPointResponse>(req, "DescribeRocketMQPublicAccessPoint");
        }

        /// <summary>
        /// Query the public network access point information of a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For public network access point information of 5.x clusters, refer to the API Documentation [DescribeInstance](https://www.tencentcloud.com/document/api/1493/97866?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQPublicAccessPointRequest"/></param>
        /// <returns><see cref="DescribeRocketMQPublicAccessPointResponse"/></returns>
        public DescribeRocketMQPublicAccessPointResponse DescribeRocketMQPublicAccessPointSync(DescribeRocketMQPublicAccessPointRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQPublicAccessPointResponse>(req, "DescribeRocketMQPublicAccessPoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of roles.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the List API Documentation [DescribeRoleList](https://www.tencentcloud.com/document/api/1493/98862?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQRolesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQRolesResponse"/></returns>
        public Task<DescribeRocketMQRolesResponse> DescribeRocketMQRoles(DescribeRocketMQRolesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQRolesResponse>(req, "DescribeRocketMQRoles");
        }

        /// <summary>
        /// This API is used to query the list of roles.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the List API Documentation [DescribeRoleList](https://www.tencentcloud.com/document/api/1493/98862?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQRolesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQRolesResponse"/></returns>
        public DescribeRocketMQRolesResponse DescribeRocketMQRolesSync(DescribeRocketMQRolesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQRolesResponse>(req, "DescribeRocketMQRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Used to obtain the RocketMQ metric sorting list, such as sorting topics under a cluster instance by the most occupied storage space.
        /// This API is used for applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. The feature is not supported yet for 5.x clusters.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopUsagesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopUsagesResponse"/></returns>
        public Task<DescribeRocketMQTopUsagesResponse> DescribeRocketMQTopUsages(DescribeRocketMQTopUsagesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopUsagesResponse>(req, "DescribeRocketMQTopUsages");
        }

        /// <summary>
        /// Used to obtain the RocketMQ metric sorting list, such as sorting topics under a cluster instance by the most occupied storage space.
        /// This API is used for applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. The feature is not supported yet for 5.x clusters.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopUsagesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopUsagesResponse"/></returns>
        public DescribeRocketMQTopUsagesResponse DescribeRocketMQTopUsagesSync(DescribeRocketMQTopUsagesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopUsagesResponse>(req, "DescribeRocketMQTopUsages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to obtain RocketMQ topic details.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicResponse"/></returns>
        public Task<DescribeRocketMQTopicResponse> DescribeRocketMQTopic(DescribeRocketMQTopicRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicResponse>(req, "DescribeRocketMQTopic");
        }

        /// <summary>
        /// This API is used to obtain RocketMQ topic details.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicResponse"/></returns>
        public DescribeRocketMQTopicResponse DescribeRocketMQTopicSync(DescribeRocketMQTopicRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicResponse>(req, "DescribeRocketMQTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the RocketMQ message list.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the List API Documentation for query messages at [DescribeMessageList](https://www.tencentcloud.com/document/api/1493/114593?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicMsgsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicMsgsResponse"/></returns>
        public Task<DescribeRocketMQTopicMsgsResponse> DescribeRocketMQTopicMsgs(DescribeRocketMQTopicMsgsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicMsgsResponse>(req, "DescribeRocketMQTopicMsgs");
        }

        /// <summary>
        /// Query the RocketMQ message list.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the List API Documentation for query messages at [DescribeMessageList](https://www.tencentcloud.com/document/api/1493/114593?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicMsgsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicMsgsResponse"/></returns>
        public DescribeRocketMQTopicMsgsResponse DescribeRocketMQTopicMsgsSync(DescribeRocketMQTopicMsgsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicMsgsResponse>(req, "DescribeRocketMQTopicMsgs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the production detail list of RocketMQ topics.
        /// This API is used for applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. The feature is not supported yet for 5.x clusters.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicStatsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicStatsResponse"/></returns>
        public Task<DescribeRocketMQTopicStatsResponse> DescribeRocketMQTopicStats(DescribeRocketMQTopicStatsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicStatsResponse>(req, "DescribeRocketMQTopicStats");
        }

        /// <summary>
        /// Query the production detail list of RocketMQ topics.
        /// This API is used for applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. The feature is not supported yet for 5.x clusters.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicStatsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicStatsResponse"/></returns>
        public DescribeRocketMQTopicStatsResponse DescribeRocketMQTopicStatsSync(DescribeRocketMQTopicStatsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicStatsResponse>(req, "DescribeRocketMQTopicStats")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the RocketMQ topic list.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeTopicList](https://www.tencentcloud.com/document/api/1493/96030?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicsResponse"/></returns>
        public Task<DescribeRocketMQTopicsResponse> DescribeRocketMQTopics(DescribeRocketMQTopicsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicsResponse>(req, "DescribeRocketMQTopics");
        }

        /// <summary>
        /// Query the RocketMQ topic list.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeTopicList](https://www.tencentcloud.com/document/api/1493/96030?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicsRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicsResponse"/></returns>
        public DescribeRocketMQTopicsResponse DescribeRocketMQTopicsSync(DescribeRocketMQTopicsRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicsResponse>(req, "DescribeRocketMQTopics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of subscribed topics for a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeTopicListByGroup](https://www.tencentcloud.com/document/api/1493/115314?from_cn_redirect=1) to query the list of subscribed topics for a consumption group.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicsByGroupRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicsByGroupResponse"/></returns>
        public Task<DescribeRocketMQTopicsByGroupResponse> DescribeRocketMQTopicsByGroup(DescribeRocketMQTopicsByGroupRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicsByGroupResponse>(req, "DescribeRocketMQTopicsByGroup");
        }

        /// <summary>
        /// This API is used to query the list of subscribed topics for a RocketMQ consumption group.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeTopicListByGroup](https://www.tencentcloud.com/document/api/1493/115314?from_cn_redirect=1) to query the list of subscribed topics for a consumption group.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQTopicsByGroupRequest"/></param>
        /// <returns><see cref="DescribeRocketMQTopicsByGroupResponse"/></returns>
        public DescribeRocketMQTopicsByGroupResponse DescribeRocketMQTopicsByGroupSync(DescribeRocketMQTopicsByGroupRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQTopicsByGroupResponse>(req, "DescribeRocketMQTopicsByGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query RocketMQ cluster info.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeInstance](https://www.tencentcloud.com/document/api/1493/97866?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQVipInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeRocketMQVipInstanceDetailResponse"/></returns>
        public Task<DescribeRocketMQVipInstanceDetailResponse> DescribeRocketMQVipInstanceDetail(DescribeRocketMQVipInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQVipInstanceDetailResponse>(req, "DescribeRocketMQVipInstanceDetail");
        }

        /// <summary>
        /// Query RocketMQ cluster info.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeInstance](https://www.tencentcloud.com/document/api/1493/97866?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQVipInstanceDetailRequest"/></param>
        /// <returns><see cref="DescribeRocketMQVipInstanceDetailResponse"/></returns>
        public DescribeRocketMQVipInstanceDetailResponse DescribeRocketMQVipInstanceDetailSync(DescribeRocketMQVipInstanceDetailRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQVipInstanceDetailResponse>(req, "DescribeRocketMQVipInstanceDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Query the RocketMQ 4.x cluster list.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeInstanceList](https://www.tencentcloud.com/document/api/1493/96028?from_cn_redirect=1), or use the [DescribeFusionInstanceList](https://www.tencentcloud.com/document/api/1493/106745?from_cn_redirect=1) API applicable to all cluster types.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQVipInstancesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQVipInstancesResponse"/></returns>
        public Task<DescribeRocketMQVipInstancesResponse> DescribeRocketMQVipInstances(DescribeRocketMQVipInstancesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQVipInstancesResponse>(req, "DescribeRocketMQVipInstances");
        }

        /// <summary>
        /// Query the RocketMQ 4.x cluster list.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [DescribeInstanceList](https://www.tencentcloud.com/document/api/1493/96028?from_cn_redirect=1), or use the [DescribeFusionInstanceList](https://www.tencentcloud.com/document/api/1493/106745?from_cn_redirect=1) API applicable to all cluster types.
        /// </summary>
        /// <param name="req"><see cref="DescribeRocketMQVipInstancesRequest"/></param>
        /// <returns><see cref="DescribeRocketMQVipInstancesResponse"/></returns>
        public DescribeRocketMQVipInstancesResponse DescribeRocketMQVipInstancesSync(DescribeRocketMQVipInstancesRequest req)
        {
            return InternalRequestAsync<DescribeRocketMQVipInstancesResponse>(req, "DescribeRocketMQVipInstances")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the list of roles.
        /// </summary>
        /// <param name="req"><see cref="DescribeRolesRequest"/></param>
        /// <returns><see cref="DescribeRolesResponse"/></returns>
        public Task<DescribeRolesResponse> DescribeRoles(DescribeRolesRequest req)
        {
            return InternalRequestAsync<DescribeRolesResponse>(req, "DescribeRoles");
        }

        /// <summary>
        /// This API is used to get the list of roles.
        /// </summary>
        /// <param name="req"><see cref="DescribeRolesRequest"/></param>
        /// <returns><see cref="DescribeRolesResponse"/></returns>
        public DescribeRolesResponse DescribeRolesSync(DescribeRolesRequest req)
        {
            return InternalRequestAsync<DescribeRolesResponse>(req, "DescribeRoles")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query the list of subscribers under the specified environment and topic.
        /// </summary>
        /// <param name="req"><see cref="DescribeSubscriptionsRequest"/></param>
        /// <returns><see cref="DescribeSubscriptionsResponse"/></returns>
        public Task<DescribeSubscriptionsResponse> DescribeSubscriptions(DescribeSubscriptionsRequest req)
        {
            return InternalRequestAsync<DescribeSubscriptionsResponse>(req, "DescribeSubscriptions");
        }

        /// <summary>
        /// This API is used to query the list of subscribers under the specified environment and topic.
        /// </summary>
        /// <param name="req"><see cref="DescribeSubscriptionsRequest"/></param>
        /// <returns><see cref="DescribeSubscriptionsResponse"/></returns>
        public DescribeSubscriptionsResponse DescribeSubscriptionsSync(DescribeSubscriptionsRequest req)
        {
            return InternalRequestAsync<DescribeSubscriptionsResponse>(req, "DescribeSubscriptions")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to query messages.
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicMsgsRequest"/></param>
        /// <returns><see cref="DescribeTopicMsgsResponse"/></returns>
        public Task<DescribeTopicMsgsResponse> DescribeTopicMsgs(DescribeTopicMsgsRequest req)
        {
            return InternalRequestAsync<DescribeTopicMsgsResponse>(req, "DescribeTopicMsgs");
        }

        /// <summary>
        /// This API is used to query messages.
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicMsgsRequest"/></param>
        /// <returns><see cref="DescribeTopicMsgsResponse"/></returns>
        public DescribeTopicMsgsResponse DescribeTopicMsgsSync(DescribeTopicMsgsRequest req)
        {
            return InternalRequestAsync<DescribeTopicMsgsResponse>(req, "DescribeTopicMsgs")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to get the list of topics under an environment.
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicsRequest"/></param>
        /// <returns><see cref="DescribeTopicsResponse"/></returns>
        public Task<DescribeTopicsResponse> DescribeTopics(DescribeTopicsRequest req)
        {
            return InternalRequestAsync<DescribeTopicsResponse>(req, "DescribeTopics");
        }

        /// <summary>
        /// This API is used to get the list of topics under an environment.
        /// </summary>
        /// <param name="req"><see cref="DescribeTopicsRequest"/></param>
        /// <returns><see cref="DescribeTopicsResponse"/></returns>
        public DescribeTopicsResponse DescribeTopicsSync(DescribeTopicsRequest req)
        {
            return InternalRequestAsync<DescribeTopicsResponse>(req, "DescribeTopics")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Export the RocketMQ message details.
        /// </summary>
        /// <param name="req"><see cref="ExportRocketMQMessageDetailRequest"/></param>
        /// <returns><see cref="ExportRocketMQMessageDetailResponse"/></returns>
        public Task<ExportRocketMQMessageDetailResponse> ExportRocketMQMessageDetail(ExportRocketMQMessageDetailRequest req)
        {
            return InternalRequestAsync<ExportRocketMQMessageDetailResponse>(req, "ExportRocketMQMessageDetail");
        }

        /// <summary>
        /// Export the RocketMQ message details.
        /// </summary>
        /// <param name="req"><see cref="ExportRocketMQMessageDetailRequest"/></param>
        /// <returns><see cref="ExportRocketMQMessageDetailResponse"/></returns>
        public ExportRocketMQMessageDetailResponse ExportRocketMQMessageDetailSync(ExportRocketMQMessageDetailRequest req)
        {
            return InternalRequestAsync<ExportRocketMQMessageDetailResponse>(req, "ExportRocketMQMessageDetail")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update a cluster.
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterRequest"/></param>
        /// <returns><see cref="ModifyClusterResponse"/></returns>
        public Task<ModifyClusterResponse> ModifyCluster(ModifyClusterRequest req)
        {
            return InternalRequestAsync<ModifyClusterResponse>(req, "ModifyCluster");
        }

        /// <summary>
        /// This API is used to update a cluster.
        /// </summary>
        /// <param name="req"><see cref="ModifyClusterRequest"/></param>
        /// <returns><see cref="ModifyClusterResponse"/></returns>
        public ModifyClusterResponse ModifyClusterSync(ModifyClusterRequest req)
        {
            return InternalRequestAsync<ModifyClusterResponse>(req, "ModifyCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the attributes of a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="ModifyCmqQueueAttributeRequest"/></param>
        /// <returns><see cref="ModifyCmqQueueAttributeResponse"/></returns>
        public Task<ModifyCmqQueueAttributeResponse> ModifyCmqQueueAttribute(ModifyCmqQueueAttributeRequest req)
        {
            return InternalRequestAsync<ModifyCmqQueueAttributeResponse>(req, "ModifyCmqQueueAttribute");
        }

        /// <summary>
        /// This API is used to modify the attributes of a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="ModifyCmqQueueAttributeRequest"/></param>
        /// <returns><see cref="ModifyCmqQueueAttributeResponse"/></returns>
        public ModifyCmqQueueAttributeResponse ModifyCmqQueueAttributeSync(ModifyCmqQueueAttributeRequest req)
        {
            return InternalRequestAsync<ModifyCmqQueueAttributeResponse>(req, "ModifyCmqQueueAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the attributes of a CMQ subscription.
        /// </summary>
        /// <param name="req"><see cref="ModifyCmqSubscriptionAttributeRequest"/></param>
        /// <returns><see cref="ModifyCmqSubscriptionAttributeResponse"/></returns>
        public Task<ModifyCmqSubscriptionAttributeResponse> ModifyCmqSubscriptionAttribute(ModifyCmqSubscriptionAttributeRequest req)
        {
            return InternalRequestAsync<ModifyCmqSubscriptionAttributeResponse>(req, "ModifyCmqSubscriptionAttribute");
        }

        /// <summary>
        /// This API is used to modify the attributes of a CMQ subscription.
        /// </summary>
        /// <param name="req"><see cref="ModifyCmqSubscriptionAttributeRequest"/></param>
        /// <returns><see cref="ModifyCmqSubscriptionAttributeResponse"/></returns>
        public ModifyCmqSubscriptionAttributeResponse ModifyCmqSubscriptionAttributeSync(ModifyCmqSubscriptionAttributeRequest req)
        {
            return InternalRequestAsync<ModifyCmqSubscriptionAttributeResponse>(req, "ModifyCmqSubscriptionAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the attributes of a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="ModifyCmqTopicAttributeRequest"/></param>
        /// <returns><see cref="ModifyCmqTopicAttributeResponse"/></returns>
        public Task<ModifyCmqTopicAttributeResponse> ModifyCmqTopicAttribute(ModifyCmqTopicAttributeRequest req)
        {
            return InternalRequestAsync<ModifyCmqTopicAttributeResponse>(req, "ModifyCmqTopicAttribute");
        }

        /// <summary>
        /// This API is used to modify the attributes of a CMQ topic.
        /// </summary>
        /// <param name="req"><see cref="ModifyCmqTopicAttributeRequest"/></param>
        /// <returns><see cref="ModifyCmqTopicAttributeResponse"/></returns>
        public ModifyCmqTopicAttributeResponse ModifyCmqTopicAttributeSync(ModifyCmqTopicAttributeRequest req)
        {
            return InternalRequestAsync<ModifyCmqTopicAttributeResponse>(req, "ModifyCmqTopicAttribute")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the attributes of the specified namespace.
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentAttributesRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentAttributesResponse"/></returns>
        public Task<ModifyEnvironmentAttributesResponse> ModifyEnvironmentAttributes(ModifyEnvironmentAttributesRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentAttributesResponse>(req, "ModifyEnvironmentAttributes");
        }

        /// <summary>
        /// This API is used to modify the attributes of the specified namespace.
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentAttributesRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentAttributesResponse"/></returns>
        public ModifyEnvironmentAttributesResponse ModifyEnvironmentAttributesSync(ModifyEnvironmentAttributesRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentAttributesResponse>(req, "ModifyEnvironmentAttributes")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify an environment role.
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentRoleRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentRoleResponse"/></returns>
        public Task<ModifyEnvironmentRoleResponse> ModifyEnvironmentRole(ModifyEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentRoleResponse>(req, "ModifyEnvironmentRole");
        }

        /// <summary>
        /// This API is used to modify an environment role.
        /// </summary>
        /// <param name="req"><see cref="ModifyEnvironmentRoleRequest"/></param>
        /// <returns><see cref="ModifyEnvironmentRoleResponse"/></returns>
        public ModifyEnvironmentRoleResponse ModifyEnvironmentRoleSync(ModifyEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<ModifyEnvironmentRoleResponse>(req, "ModifyEnvironmentRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the public network security policy for pulsar Pro Edition.
        /// </summary>
        /// <param name="req"><see cref="ModifyPublicNetworkSecurityPolicyRequest"/></param>
        /// <returns><see cref="ModifyPublicNetworkSecurityPolicyResponse"/></returns>
        public Task<ModifyPublicNetworkSecurityPolicyResponse> ModifyPublicNetworkSecurityPolicy(ModifyPublicNetworkSecurityPolicyRequest req)
        {
            return InternalRequestAsync<ModifyPublicNetworkSecurityPolicyResponse>(req, "ModifyPublicNetworkSecurityPolicy");
        }

        /// <summary>
        /// This API is used to modify the public network security policy for pulsar Pro Edition.
        /// </summary>
        /// <param name="req"><see cref="ModifyPublicNetworkSecurityPolicyRequest"/></param>
        /// <returns><see cref="ModifyPublicNetworkSecurityPolicyResponse"/></returns>
        public ModifyPublicNetworkSecurityPolicyResponse ModifyPublicNetworkSecurityPolicySync(ModifyPublicNetworkSecurityPolicyRequest req)
        {
            return InternalRequestAsync<ModifyPublicNetworkSecurityPolicyResponse>(req, "ModifyPublicNetworkSecurityPolicy")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify RabbitMQ permissions.
        /// </summary>
        /// <param name="req"><see cref="ModifyRabbitMQPermissionRequest"/></param>
        /// <returns><see cref="ModifyRabbitMQPermissionResponse"/></returns>
        public Task<ModifyRabbitMQPermissionResponse> ModifyRabbitMQPermission(ModifyRabbitMQPermissionRequest req)
        {
            return InternalRequestAsync<ModifyRabbitMQPermissionResponse>(req, "ModifyRabbitMQPermission");
        }

        /// <summary>
        /// This API is used to modify RabbitMQ permissions.
        /// </summary>
        /// <param name="req"><see cref="ModifyRabbitMQPermissionRequest"/></param>
        /// <returns><see cref="ModifyRabbitMQPermissionResponse"/></returns>
        public ModifyRabbitMQPermissionResponse ModifyRabbitMQPermissionSync(ModifyRabbitMQPermissionRequest req)
        {
            return InternalRequestAsync<ModifyRabbitMQPermissionResponse>(req, "ModifyRabbitMQPermission")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a TDMQ for RabbitMQ user.
        /// </summary>
        /// <param name="req"><see cref="ModifyRabbitMQUserRequest"/></param>
        /// <returns><see cref="ModifyRabbitMQUserResponse"/></returns>
        public Task<ModifyRabbitMQUserResponse> ModifyRabbitMQUser(ModifyRabbitMQUserRequest req)
        {
            return InternalRequestAsync<ModifyRabbitMQUserResponse>(req, "ModifyRabbitMQUser");
        }

        /// <summary>
        /// This API is used to modify a TDMQ for RabbitMQ user.
        /// </summary>
        /// <param name="req"><see cref="ModifyRabbitMQUserRequest"/></param>
        /// <returns><see cref="ModifyRabbitMQUserResponse"/></returns>
        public ModifyRabbitMQUserResponse ModifyRabbitMQUserSync(ModifyRabbitMQUserRequest req)
        {
            return InternalRequestAsync<ModifyRabbitMQUserResponse>(req, "ModifyRabbitMQUser")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a TDMQ for RabbitMQ vhost.
        /// </summary>
        /// <param name="req"><see cref="ModifyRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="ModifyRabbitMQVirtualHostResponse"/></returns>
        public Task<ModifyRabbitMQVirtualHostResponse> ModifyRabbitMQVirtualHost(ModifyRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<ModifyRabbitMQVirtualHostResponse>(req, "ModifyRabbitMQVirtualHost");
        }

        /// <summary>
        /// This API is used to modify a TDMQ for RabbitMQ vhost.
        /// </summary>
        /// <param name="req"><see cref="ModifyRabbitMQVirtualHostRequest"/></param>
        /// <returns><see cref="ModifyRabbitMQVirtualHostResponse"/></returns>
        public ModifyRabbitMQVirtualHostResponse ModifyRabbitMQVirtualHostSync(ModifyRabbitMQVirtualHostRequest req)
        {
            return InternalRequestAsync<ModifyRabbitMQVirtualHostResponse>(req, "ModifyRabbitMQVirtualHost")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the attributes of a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, refer to the API documentation [ModifyRocketMQInstance](https://www.tencentcloud.com/document/api/1179/108862?from_cn_redirect=1). For 5.x clusters, refer to the API documentation [ModifyInstance](https://www.tencentcloud.com/document/api/1493/97865?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQClusterRequest"/></param>
        /// <returns><see cref="ModifyRocketMQClusterResponse"/></returns>
        public Task<ModifyRocketMQClusterResponse> ModifyRocketMQCluster(ModifyRocketMQClusterRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQClusterResponse>(req, "ModifyRocketMQCluster");
        }

        /// <summary>
        /// This API is used to modify the attributes of a RocketMQ cluster.
        /// This API is applicable to clusters: 4.x virtual cluster. For 4.x dedicated or generic clusters, refer to the API documentation [ModifyRocketMQInstance](https://www.tencentcloud.com/document/api/1179/108862?from_cn_redirect=1). For 5.x clusters, refer to the API documentation [ModifyInstance](https://www.tencentcloud.com/document/api/1493/97865?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQClusterRequest"/></param>
        /// <returns><see cref="ModifyRocketMQClusterResponse"/></returns>
        public ModifyRocketMQClusterResponse ModifyRocketMQClusterSync(ModifyRocketMQClusterRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQClusterResponse>(req, "ModifyRocketMQCluster")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Modify role authorization.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyRole](https://www.tencentcloud.com/document/api/1493/98861?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQEnvironmentRoleRequest"/></param>
        /// <returns><see cref="ModifyRocketMQEnvironmentRoleResponse"/></returns>
        public Task<ModifyRocketMQEnvironmentRoleResponse> ModifyRocketMQEnvironmentRole(ModifyRocketMQEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQEnvironmentRoleResponse>(req, "ModifyRocketMQEnvironmentRole");
        }

        /// <summary>
        /// Modify role authorization.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyRole](https://www.tencentcloud.com/document/api/1493/98861?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQEnvironmentRoleRequest"/></param>
        /// <returns><see cref="ModifyRocketMQEnvironmentRoleResponse"/></returns>
        public ModifyRocketMQEnvironmentRoleResponse ModifyRocketMQEnvironmentRoleSync(ModifyRocketMQEnvironmentRoleRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQEnvironmentRoleResponse>(req, "ModifyRocketMQEnvironmentRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Modify a RocketMQ consumption group property.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyConsumerGroup](https://www.tencentcloud.com/document/api/1493/97940?from_cn_redirect=1) to modify the consumer group's attributes.
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQGroupRequest"/></param>
        /// <returns><see cref="ModifyRocketMQGroupResponse"/></returns>
        public Task<ModifyRocketMQGroupResponse> ModifyRocketMQGroup(ModifyRocketMQGroupRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQGroupResponse>(req, "ModifyRocketMQGroup");
        }

        /// <summary>
        /// Modify a RocketMQ consumption group property.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyConsumerGroup](https://www.tencentcloud.com/document/api/1493/97940?from_cn_redirect=1) to modify the consumer group's attributes.
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQGroupRequest"/></param>
        /// <returns><see cref="ModifyRocketMQGroupResponse"/></returns>
        public ModifyRocketMQGroupResponse ModifyRocketMQGroupSync(ModifyRocketMQGroupRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQGroupResponse>(req, "ModifyRocketMQGroup")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Modify RocketMQ Dedicated or Generic Cluster Property.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyInstance](https://www.tencentcloud.com/document/api/1493/97865?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQInstanceRequest"/></param>
        /// <returns><see cref="ModifyRocketMQInstanceResponse"/></returns>
        public Task<ModifyRocketMQInstanceResponse> ModifyRocketMQInstance(ModifyRocketMQInstanceRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQInstanceResponse>(req, "ModifyRocketMQInstance");
        }

        /// <summary>
        /// Modify RocketMQ Dedicated or Generic Cluster Property.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyInstance](https://www.tencentcloud.com/document/api/1493/97865?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQInstanceRequest"/></param>
        /// <returns><see cref="ModifyRocketMQInstanceResponse"/></returns>
        public ModifyRocketMQInstanceResponse ModifyRocketMQInstanceSync(ModifyRocketMQInstanceRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQInstanceResponse>(req, "ModifyRocketMQInstance")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the RocketMQ dedicated cluster configuration, supporting upgrades of instance specification, number of nodes and storage, as well as downgrades of instance specification. After initiating order and completing payment, it will enter the instance configuration change process. You can check whether the change is completed via [DescribeRocketMQVipInstances](https://www.tencentcloud.com/document/api/1179/80903?from_cn_redirect=1).
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyInstance](https://www.tencentcloud.com/document/api/1493/97865?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQInstanceSpecRequest"/></param>
        /// <returns><see cref="ModifyRocketMQInstanceSpecResponse"/></returns>
        public Task<ModifyRocketMQInstanceSpecResponse> ModifyRocketMQInstanceSpec(ModifyRocketMQInstanceSpecRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQInstanceSpecResponse>(req, "ModifyRocketMQInstanceSpec");
        }

        /// <summary>
        /// This API is used to modify the RocketMQ dedicated cluster configuration, supporting upgrades of instance specification, number of nodes and storage, as well as downgrades of instance specification. After initiating order and completing payment, it will enter the instance configuration change process. You can check whether the change is completed via [DescribeRocketMQVipInstances](https://www.tencentcloud.com/document/api/1179/80903?from_cn_redirect=1).
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyInstance](https://www.tencentcloud.com/document/api/1493/97865?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQInstanceSpecRequest"/></param>
        /// <returns><see cref="ModifyRocketMQInstanceSpecResponse"/></returns>
        public ModifyRocketMQInstanceSpecResponse ModifyRocketMQInstanceSpecSync(ModifyRocketMQInstanceSpecRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQInstanceSpecResponse>(req, "ModifyRocketMQInstanceSpec")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to update a RocketMQ namespace.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQNamespaceRequest"/></param>
        /// <returns><see cref="ModifyRocketMQNamespaceResponse"/></returns>
        public Task<ModifyRocketMQNamespaceResponse> ModifyRocketMQNamespace(ModifyRocketMQNamespaceRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQNamespaceResponse>(req, "ModifyRocketMQNamespace");
        }

        /// <summary>
        /// This API is used to update a RocketMQ namespace.
        /// This API is applicable to clusters: 4.x virtual cluster and 4.x dedicated cluster. Other cluster types do not support this feature.
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQNamespaceRequest"/></param>
        /// <returns><see cref="ModifyRocketMQNamespaceResponse"/></returns>
        public ModifyRocketMQNamespaceResponse ModifyRocketMQNamespaceSync(ModifyRocketMQNamespaceRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQNamespaceResponse>(req, "ModifyRocketMQNamespace")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Modify a role.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyRole](https://www.tencentcloud.com/document/api/1493/98861?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQRoleRequest"/></param>
        /// <returns><see cref="ModifyRocketMQRoleResponse"/></returns>
        public Task<ModifyRocketMQRoleResponse> ModifyRocketMQRole(ModifyRocketMQRoleRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQRoleResponse>(req, "ModifyRocketMQRole");
        }

        /// <summary>
        /// Modify a role.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyRole](https://www.tencentcloud.com/document/api/1493/98861?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQRoleRequest"/></param>
        /// <returns><see cref="ModifyRocketMQRoleResponse"/></returns>
        public ModifyRocketMQRoleResponse ModifyRocketMQRoleSync(ModifyRocketMQRoleRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQRoleResponse>(req, "ModifyRocketMQRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify RocketMQ topic attributes.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyTopic](https://www.tencentcloud.com/document/api/1493/97944?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQTopicRequest"/></param>
        /// <returns><see cref="ModifyRocketMQTopicResponse"/></returns>
        public Task<ModifyRocketMQTopicResponse> ModifyRocketMQTopic(ModifyRocketMQTopicRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQTopicResponse>(req, "ModifyRocketMQTopic");
        }

        /// <summary>
        /// This API is used to modify RocketMQ topic attributes.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ModifyTopic](https://www.tencentcloud.com/document/api/1493/97944?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="ModifyRocketMQTopicRequest"/></param>
        /// <returns><see cref="ModifyRocketMQTopicResponse"/></returns>
        public ModifyRocketMQTopicResponse ModifyRocketMQTopicSync(ModifyRocketMQTopicRequest req)
        {
            return InternalRequestAsync<ModifyRocketMQTopicResponse>(req, "ModifyRocketMQTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify a role.
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleRequest"/></param>
        /// <returns><see cref="ModifyRoleResponse"/></returns>
        public Task<ModifyRoleResponse> ModifyRole(ModifyRoleRequest req)
        {
            return InternalRequestAsync<ModifyRoleResponse>(req, "ModifyRole");
        }

        /// <summary>
        /// This API is used to modify a role.
        /// </summary>
        /// <param name="req"><see cref="ModifyRoleRequest"/></param>
        /// <returns><see cref="ModifyRoleResponse"/></returns>
        public ModifyRoleResponse ModifyRoleSync(ModifyRoleRequest req)
        {
            return InternalRequestAsync<ModifyRoleResponse>(req, "ModifyRole")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to modify the topic remarks and number of partitions.
        /// </summary>
        /// <param name="req"><see cref="ModifyTopicRequest"/></param>
        /// <returns><see cref="ModifyTopicResponse"/></returns>
        public Task<ModifyTopicResponse> ModifyTopic(ModifyTopicRequest req)
        {
            return InternalRequestAsync<ModifyTopicResponse>(req, "ModifyTopic");
        }

        /// <summary>
        /// This API is used to modify the topic remarks and number of partitions.
        /// </summary>
        /// <param name="req"><see cref="ModifyTopicRequest"/></param>
        /// <returns><see cref="ModifyTopicResponse"/></returns>
        public ModifyTopicResponse ModifyTopicSync(ModifyTopicRequest req)
        {
            return InternalRequestAsync<ModifyTopicResponse>(req, "ModifyTopic")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to send a CMQ topic message.
        /// </summary>
        /// <param name="req"><see cref="PublishCmqMsgRequest"/></param>
        /// <returns><see cref="PublishCmqMsgResponse"/></returns>
        public Task<PublishCmqMsgResponse> PublishCmqMsg(PublishCmqMsgRequest req)
        {
            return InternalRequestAsync<PublishCmqMsgResponse>(req, "PublishCmqMsg");
        }

        /// <summary>
        /// This API is used to send a CMQ topic message.
        /// </summary>
        /// <param name="req"><see cref="PublishCmqMsgRequest"/></param>
        /// <returns><see cref="PublishCmqMsgResponse"/></returns>
        public PublishCmqMsgResponse PublishCmqMsgSync(PublishCmqMsgRequest req)
        {
            return InternalRequestAsync<PublishCmqMsgResponse>(req, "PublishCmqMsg")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to receive messages sent to a specified Partitioned Topic. It supports only Partitioned Topic type. When there are no messages in the Partitioned Topic but the API is still called, it throws a ReceiveTimeout exception.
        /// 
        /// This API is used to batch receive policies.
        /// 
        /// This API is used to provide the following three parameters:.
        /// 
        /// MaxNumMessages: The maximum number of messages returned by the Receive API each time when using BatchReceive.
        /// MaxNumBytes: the maximum size of messages returned by the Receive API in a single BatchReceive operation, in bytes.
        /// Timeout: The maximum timeout period for each Receive API call when using BatchReceive is how long, in MS.
        /// 
        /// This API is used to disable the BatchReceive feature if none of the three parameters are specified. If any one of the three parameters has a value greater than 0, BatchReceive is enabled. BatchReceive completes when reaching the threshold specified in any one of the three parameters.
        /// 
        /// Note: MaxNumMessages and MaxNumBytes are subject to the size of ReceiveQueueSize for each receipt of messages. If ReceiveQueueSize is set to 5 and MaxNumMessages is set to 10, then BatchReceive will receive at most 5 messages at once rather than 10.
        /// 
        /// 
        /// 
        /// This API is used to return multiple messages at one time.
        /// 
        /// This API is used to Split multiple messages with the special character '###', allowing the business side to use Split tools in different languages to separate messages after receiving them.
        /// Multiple MessageIDs use the special character '###' to separate with each other. After receiving the message, the business side can leverage the Split tool provided by different languages to separate different messages. (Used for filling in the necessary MessageID field information when calling the AcknowledgeMessage API.).
        /// </summary>
        /// <param name="req"><see cref="ReceiveMessageRequest"/></param>
        /// <returns><see cref="ReceiveMessageResponse"/></returns>
        public Task<ReceiveMessageResponse> ReceiveMessage(ReceiveMessageRequest req)
        {
            return InternalRequestAsync<ReceiveMessageResponse>(req, "ReceiveMessage");
        }

        /// <summary>
        /// This API is used to receive messages sent to a specified Partitioned Topic. It supports only Partitioned Topic type. When there are no messages in the Partitioned Topic but the API is still called, it throws a ReceiveTimeout exception.
        /// 
        /// This API is used to batch receive policies.
        /// 
        /// This API is used to provide the following three parameters:.
        /// 
        /// MaxNumMessages: The maximum number of messages returned by the Receive API each time when using BatchReceive.
        /// MaxNumBytes: the maximum size of messages returned by the Receive API in a single BatchReceive operation, in bytes.
        /// Timeout: The maximum timeout period for each Receive API call when using BatchReceive is how long, in MS.
        /// 
        /// This API is used to disable the BatchReceive feature if none of the three parameters are specified. If any one of the three parameters has a value greater than 0, BatchReceive is enabled. BatchReceive completes when reaching the threshold specified in any one of the three parameters.
        /// 
        /// Note: MaxNumMessages and MaxNumBytes are subject to the size of ReceiveQueueSize for each receipt of messages. If ReceiveQueueSize is set to 5 and MaxNumMessages is set to 10, then BatchReceive will receive at most 5 messages at once rather than 10.
        /// 
        /// 
        /// 
        /// This API is used to return multiple messages at one time.
        /// 
        /// This API is used to Split multiple messages with the special character '###', allowing the business side to use Split tools in different languages to separate messages after receiving them.
        /// Multiple MessageIDs use the special character '###' to separate with each other. After receiving the message, the business side can leverage the Split tool provided by different languages to separate different messages. (Used for filling in the necessary MessageID field information when calling the AcknowledgeMessage API.).
        /// </summary>
        /// <param name="req"><see cref="ReceiveMessageRequest"/></param>
        /// <returns><see cref="ReceiveMessageResponse"/></returns>
        public ReceiveMessageResponse ReceiveMessageSync(ReceiveMessageRequest req)
        {
            return InternalRequestAsync<ReceiveMessageResponse>(req, "ReceiveMessage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to rewind a message by timestamp, accurate down to the millisecond.
        /// </summary>
        /// <param name="req"><see cref="ResetMsgSubOffsetByTimestampRequest"/></param>
        /// <returns><see cref="ResetMsgSubOffsetByTimestampResponse"/></returns>
        public Task<ResetMsgSubOffsetByTimestampResponse> ResetMsgSubOffsetByTimestamp(ResetMsgSubOffsetByTimestampRequest req)
        {
            return InternalRequestAsync<ResetMsgSubOffsetByTimestampResponse>(req, "ResetMsgSubOffsetByTimestamp");
        }

        /// <summary>
        /// This API is used to rewind a message by timestamp, accurate down to the millisecond.
        /// </summary>
        /// <param name="req"><see cref="ResetMsgSubOffsetByTimestampRequest"/></param>
        /// <returns><see cref="ResetMsgSubOffsetByTimestampResponse"/></returns>
        public ResetMsgSubOffsetByTimestampResponse ResetMsgSubOffsetByTimestampSync(ResetMsgSubOffsetByTimestampRequest req)
        {
            return InternalRequestAsync<ResetMsgSubOffsetByTimestampResponse>(req, "ResetMsgSubOffsetByTimestamp")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Reset consumer offset.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ResetConsumerGroupOffset](https://www.tencentcloud.com/document/api/1493/116942?from_cn_redirect=1) to reset the consumer offset.
        /// </summary>
        /// <param name="req"><see cref="ResetRocketMQConsumerOffSetRequest"/></param>
        /// <returns><see cref="ResetRocketMQConsumerOffSetResponse"/></returns>
        public Task<ResetRocketMQConsumerOffSetResponse> ResetRocketMQConsumerOffSet(ResetRocketMQConsumerOffSetRequest req)
        {
            return InternalRequestAsync<ResetRocketMQConsumerOffSetResponse>(req, "ResetRocketMQConsumerOffSet");
        }

        /// <summary>
        /// Reset consumer offset.
        /// This API is applicable to clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, refer to the API documentation [ResetConsumerGroupOffset](https://www.tencentcloud.com/document/api/1493/116942?from_cn_redirect=1) to reset the consumer offset.
        /// </summary>
        /// <param name="req"><see cref="ResetRocketMQConsumerOffSetRequest"/></param>
        /// <returns><see cref="ResetRocketMQConsumerOffSetResponse"/></returns>
        public ResetRocketMQConsumerOffSetResponse ResetRocketMQConsumerOffSetSync(ResetRocketMQConsumerOffSetRequest req)
        {
            return InternalRequestAsync<ResetRocketMQConsumerOffSetResponse>(req, "ResetRocketMQConsumerOffSet")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Resend a RocketMQ dead letter message.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the REST API documentation for resending dead letter messages at [ResendDeadLetterMessage](https://www.tencentcloud.com/document/api/1493/114592?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="RetryRocketMQDlqMessageRequest"/></param>
        /// <returns><see cref="RetryRocketMQDlqMessageResponse"/></returns>
        public Task<RetryRocketMQDlqMessageResponse> RetryRocketMQDlqMessage(RetryRocketMQDlqMessageRequest req)
        {
            return InternalRequestAsync<RetryRocketMQDlqMessageResponse>(req, "RetryRocketMQDlqMessage");
        }

        /// <summary>
        /// Resend a RocketMQ dead letter message.
        /// Current API applicable clusters: 4.x virtual cluster, 4.x dedicated cluster, and 4.x generic cluster. For 5.x clusters, see the REST API documentation for resending dead letter messages at [ResendDeadLetterMessage](https://www.tencentcloud.com/document/api/1493/114592?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="RetryRocketMQDlqMessageRequest"/></param>
        /// <returns><see cref="RetryRocketMQDlqMessageResponse"/></returns>
        public RetryRocketMQDlqMessageResponse RetryRocketMQDlqMessageSync(RetryRocketMQDlqMessageRequest req)
        {
            return InternalRequestAsync<RetryRocketMQDlqMessageResponse>(req, "RetryRocketMQDlqMessage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to rewind a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="RewindCmqQueueRequest"/></param>
        /// <returns><see cref="RewindCmqQueueResponse"/></returns>
        public Task<RewindCmqQueueResponse> RewindCmqQueue(RewindCmqQueueRequest req)
        {
            return InternalRequestAsync<RewindCmqQueueResponse>(req, "RewindCmqQueue");
        }

        /// <summary>
        /// This API is used to rewind a CMQ queue.
        /// </summary>
        /// <param name="req"><see cref="RewindCmqQueueRequest"/></param>
        /// <returns><see cref="RewindCmqQueueResponse"/></returns>
        public RewindCmqQueueResponse RewindCmqQueueSync(RewindCmqQueueRequest req)
        {
            return InternalRequestAsync<RewindCmqQueueResponse>(req, "RewindCmqQueue")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to batch send messages.
        /// 
        /// Note: the batch message sending API in TDMQ is to package messages into a batch on the service side of TDMQ-HTTP and then send the batch as a TCP request inside the service. Therefore, when using this API, you should still follow the logic of sending a single message: each message is an independent HTTP request, and multiple HTTP requests are aggregated into one batch inside the TDMQ-HTTP service and then sent to the server; that is, batch sending messages is the same as sending a single message in terms of usage, and batch aggregation is completed inside the TDMQ-HTTP service.
        /// </summary>
        /// <param name="req"><see cref="SendBatchMessagesRequest"/></param>
        /// <returns><see cref="SendBatchMessagesResponse"/></returns>
        public Task<SendBatchMessagesResponse> SendBatchMessages(SendBatchMessagesRequest req)
        {
            return InternalRequestAsync<SendBatchMessagesResponse>(req, "SendBatchMessages");
        }

        /// <summary>
        /// This API is used to batch send messages.
        /// 
        /// Note: the batch message sending API in TDMQ is to package messages into a batch on the service side of TDMQ-HTTP and then send the batch as a TCP request inside the service. Therefore, when using this API, you should still follow the logic of sending a single message: each message is an independent HTTP request, and multiple HTTP requests are aggregated into one batch inside the TDMQ-HTTP service and then sent to the server; that is, batch sending messages is the same as sending a single message in terms of usage, and batch aggregation is completed inside the TDMQ-HTTP service.
        /// </summary>
        /// <param name="req"><see cref="SendBatchMessagesRequest"/></param>
        /// <returns><see cref="SendBatchMessagesResponse"/></returns>
        public SendBatchMessagesResponse SendBatchMessagesSync(SendBatchMessagesRequest req)
        {
            return InternalRequestAsync<SendBatchMessagesResponse>(req, "SendBatchMessages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to send a CMQ message.
        /// </summary>
        /// <param name="req"><see cref="SendCmqMsgRequest"/></param>
        /// <returns><see cref="SendCmqMsgResponse"/></returns>
        public Task<SendCmqMsgResponse> SendCmqMsg(SendCmqMsgRequest req)
        {
            return InternalRequestAsync<SendCmqMsgResponse>(req, "SendCmqMsg");
        }

        /// <summary>
        /// This API is used to send a CMQ message.
        /// </summary>
        /// <param name="req"><see cref="SendCmqMsgRequest"/></param>
        /// <returns><see cref="SendCmqMsgResponse"/></returns>
        public SendCmqMsgResponse SendCmqMsgSync(SendCmqMsgRequest req)
        {
            return InternalRequestAsync<SendCmqMsgResponse>(req, "SendCmqMsg")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to send a single message.
        /// The message cannot be sent to a persistent topic.
        /// </summary>
        /// <param name="req"><see cref="SendMessagesRequest"/></param>
        /// <returns><see cref="SendMessagesResponse"/></returns>
        public Task<SendMessagesResponse> SendMessages(SendMessagesRequest req)
        {
            return InternalRequestAsync<SendMessagesResponse>(req, "SendMessages");
        }

        /// <summary>
        /// This API is used to send a single message.
        /// The message cannot be sent to a persistent topic.
        /// </summary>
        /// <param name="req"><see cref="SendMessagesRequest"/></param>
        /// <returns><see cref="SendMessagesResponse"/></returns>
        public SendMessagesResponse SendMessagesSync(SendMessagesRequest req)
        {
            return InternalRequestAsync<SendMessagesResponse>(req, "SendMessages")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to test message sending. It cannot be used in the production environment.
        /// </summary>
        /// <param name="req"><see cref="SendMsgRequest"/></param>
        /// <returns><see cref="SendMsgResponse"/></returns>
        public Task<SendMsgResponse> SendMsg(SendMsgRequest req)
        {
            return InternalRequestAsync<SendMsgResponse>(req, "SendMsg");
        }

        /// <summary>
        /// This API is used to test message sending. It cannot be used in the production environment.
        /// </summary>
        /// <param name="req"><see cref="SendMsgRequest"/></param>
        /// <returns><see cref="SendMsgResponse"/></returns>
        public SendMsgResponse SendMsgSync(SendMsgRequest req)
        {
            return InternalRequestAsync<SendMsgResponse>(req, "SendMsg")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to send messages through RocketMQ. It is only used for sending a small number of test messages from the console and does not provide SLA. Cloud API is subject to traffic throttling. In real business scenarios, use the RocketMQ SDK to send messages.
        /// </summary>
        /// <param name="req"><see cref="SendRocketMQMessageRequest"/></param>
        /// <returns><see cref="SendRocketMQMessageResponse"/></returns>
        public Task<SendRocketMQMessageResponse> SendRocketMQMessage(SendRocketMQMessageRequest req)
        {
            return InternalRequestAsync<SendRocketMQMessageResponse>(req, "SendRocketMQMessage");
        }

        /// <summary>
        /// This API is used to send messages through RocketMQ. It is only used for sending a small number of test messages from the console and does not provide SLA. Cloud API is subject to traffic throttling. In real business scenarios, use the RocketMQ SDK to send messages.
        /// </summary>
        /// <param name="req"><see cref="SendRocketMQMessageRequest"/></param>
        /// <returns><see cref="SendRocketMQMessageResponse"/></returns>
        public SendRocketMQMessageResponse SendRocketMQMessageSync(SendRocketMQMessageRequest req)
        {
            return InternalRequestAsync<SendRocketMQMessageResponse>(req, "SendRocketMQMessage")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Enable or disable public network access, set security access policy.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For public network access point settings of 5.x clusters, refer to the API Documentation [ModifyInstanceEndpoint](https://www.tencentcloud.com/document/api/1493/115981?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="SetRocketMQPublicAccessPointRequest"/></param>
        /// <returns><see cref="SetRocketMQPublicAccessPointResponse"/></returns>
        public Task<SetRocketMQPublicAccessPointResponse> SetRocketMQPublicAccessPoint(SetRocketMQPublicAccessPointRequest req)
        {
            return InternalRequestAsync<SetRocketMQPublicAccessPointResponse>(req, "SetRocketMQPublicAccessPoint");
        }

        /// <summary>
        /// Enable or disable public network access, set security access policy.
        /// This API is applicable to clusters: 4.x dedicated cluster and 4.x generic cluster. For public network access point settings of 5.x clusters, refer to the API Documentation [ModifyInstanceEndpoint](https://www.tencentcloud.com/document/api/1493/115981?from_cn_redirect=1).
        /// </summary>
        /// <param name="req"><see cref="SetRocketMQPublicAccessPointRequest"/></param>
        /// <returns><see cref="SetRocketMQPublicAccessPointResponse"/></returns>
        public SetRocketMQPublicAccessPointResponse SetRocketMQPublicAccessPointSync(SetRocketMQPublicAccessPointRequest req)
        {
            return InternalRequestAsync<SetRocketMQPublicAccessPointResponse>(req, "SetRocketMQPublicAccessPoint")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// This API is used to unbind a CMQ dead letter queue.
        /// </summary>
        /// <param name="req"><see cref="UnbindCmqDeadLetterRequest"/></param>
        /// <returns><see cref="UnbindCmqDeadLetterResponse"/></returns>
        public Task<UnbindCmqDeadLetterResponse> UnbindCmqDeadLetter(UnbindCmqDeadLetterRequest req)
        {
            return InternalRequestAsync<UnbindCmqDeadLetterResponse>(req, "UnbindCmqDeadLetter");
        }

        /// <summary>
        /// This API is used to unbind a CMQ dead letter queue.
        /// </summary>
        /// <param name="req"><see cref="UnbindCmqDeadLetterRequest"/></param>
        /// <returns><see cref="UnbindCmqDeadLetterResponse"/></returns>
        public UnbindCmqDeadLetterResponse UnbindCmqDeadLetterSync(UnbindCmqDeadLetterRequest req)
        {
            return InternalRequestAsync<UnbindCmqDeadLetterResponse>(req, "UnbindCmqDeadLetter")
                .ConfigureAwait(false).GetAwaiter().GetResult();
        }

    }
}
