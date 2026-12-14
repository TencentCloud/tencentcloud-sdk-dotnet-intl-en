/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class CreateEventSubscriptionsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Makers site ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>List of subscribed event types. At least 1 event type is required. Valid values: deployment.created (deployment created), deployment.building (deployment building), deployment.succeeded (deployment succeeded), deployment.failed (deployment failed), deployment.promoted (deployment promoted), project.created (project created), project.deleted (project deleted), project.updated (project updated), domain.added (domain added), domain.verified (domain verified), domain.ssl.issued (domain SSL certificate issued)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventTypes")]
        public string[] EventTypes{ get; set; }

        /// <summary>
        /// <p>Notification method. Valid values: webhook (Webhook push) and internal (in-app message)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotificationType")]
        public string NotificationType{ get; set; }

        /// <summary>
        /// <p>List of subscribed project IDs. Each ID is 6 to 64 characters in length. If not specified, all projects under the site are subscribed (including projects created later)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectIds")]
        public string[] ProjectIds{ get; set; }

        /// <summary>
        /// <p>Webhook push URL. It must start with http:// or https:// and can contain up to 500 characters. This parameter is required when NotificationType is webhook</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetUrl")]
        public string TargetUrl{ get; set; }

        /// <summary>
        /// <p>Webhook authentication Token, 8 to 128 characters in length. It is carried during push for the receiver to verify the source. If not specified, it is automatically generated and returned in the output parameters</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookToken")]
        public string WebhookToken{ get; set; }

        /// <summary>
        /// <p>Whether to enable the subscription. Default value: true</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsActive")]
        public bool? IsActive{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamArraySimple(map, prefix + "EventTypes.", this.EventTypes);
            this.SetParamSimple(map, prefix + "NotificationType", this.NotificationType);
            this.SetParamArraySimple(map, prefix + "ProjectIds.", this.ProjectIds);
            this.SetParamSimple(map, prefix + "TargetUrl", this.TargetUrl);
            this.SetParamSimple(map, prefix + "WebhookToken", this.WebhookToken);
            this.SetParamSimple(map, prefix + "IsActive", this.IsActive);
        }
    }
}

