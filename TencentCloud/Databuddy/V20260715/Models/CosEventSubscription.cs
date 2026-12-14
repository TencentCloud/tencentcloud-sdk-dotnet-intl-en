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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CosEventSubscription : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// CKafka instance ID, for example, ckafka-xxxxxxxx (required when subscribing)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// CKafka topic name (required when subscribing)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// Service role name, for example, COSNotifyRole (required when subscribing; the server concatenates the full ARN based on the current tenant)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleArn")]
        public string RoleArn{ get; set; }

        /// <summary>
        /// Region where the COS bucket is located, for example, ap-guangzhou (required when subscribing; transitional solution, may be changed to server-side automatic resolution and removal later)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "RoleArn", this.RoleArn);
            this.SetParamSimple(map, prefix + "Region", this.Region);
        }
    }
}

