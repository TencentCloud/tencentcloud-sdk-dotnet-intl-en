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

namespace TencentCloud.Mqtt.V20240516.Models
{
    using System.Collections.Generic;

    public class SharedSubscriptionClient : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Client ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientId")]
        public string ClientId{ get; set; }

        /// <summary>
        /// Shared subscription group name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SharedName")]
        public string SharedName{ get; set; }

        /// <summary>
        /// Expression list of subscriptions under the shared group
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicFilter")]
        public string TopicFilter{ get; set; }

        /// <summary>
        /// Online status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Online")]
        public bool? Online{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClientId", this.ClientId);
            this.SetParamSimple(map, prefix + "SharedName", this.SharedName);
            this.SetParamSimple(map, prefix + "TopicFilter", this.TopicFilter);
            this.SetParamSimple(map, prefix + "Online", this.Online);
        }
    }
}

