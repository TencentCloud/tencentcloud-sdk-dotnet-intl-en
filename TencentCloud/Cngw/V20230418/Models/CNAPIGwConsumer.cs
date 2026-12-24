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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CNAPIGwConsumer : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Consumer ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerId")]
        public string ConsumerId{ get; set; }

        /// <summary>
        /// <p>Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time yyyy-MM-dd hh:mm:ss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>Consumer priority.</p><p>Enumeration values:</p><ul><li>High: High priority</li><li>Medium: Medium priority</li><li>Low: Low priority</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public string Priority{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Consumer group.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroups")]
        public CNAPIGwConsumerGroup[] ConsumerGroups{ get; set; }

        /// <summary>
        /// <p>Synchronization status.</p><p>Enumeration values:</p><ul><li>Fail: Failed</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public string SyncStatus{ get; set; }

        /// <summary>
        /// <p>Resource type.</p><p>Enumeration values:</p><ul><li>ModelService: Model service</li><li>Consumer: Consumer</li><li>SecretKey: Secret key</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// <p>Synchronization version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncedVersion")]
        public string SyncedVersion{ get; set; }

        /// <summary>
        /// <p>Display name of the consumer. The directory synchronization object can be different from the login name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// <p>Consumer login name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>Directory consumer status: active / disabled / soft_deleted. The original values of the existing API are retained and not converted to AIGW enums.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Consumer source: manual / sync. Directory isolation and read-only rules for synchronization objects are retained.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Origin")]
        public string Origin{ get; set; }

        /// <summary>
        /// <p>ID of the synchronization source that created this consumer. This can be empty for manual consumers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncSourceId")]
        public string SyncSourceId{ get; set; }

        /// <summary>
        /// <p>Stable identifier of the object in the external directory. This can be empty for manual consumers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalId")]
        public string ExternalId{ get; set; }

        /// <summary>
        /// <p>Available scope of the model.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelScope")]
        public AIGWModelScope ModelScope{ get; set; }

        /// <summary>
        /// <p>Effective model + provider details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveAllowedModels")]
        public AIGWAllowedModel[] EffectiveAllowedModels{ get; set; }

        /// <summary>
        /// <p>Model scope inherited from the consumer group.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerInheritModelScope")]
        public AIGWConsumerModelScope ConsumerInheritModelScope{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConsumerId", this.ConsumerId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArrayObj(map, prefix + "ConsumerGroups.", this.ConsumerGroups);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "SyncedVersion", this.SyncedVersion);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Origin", this.Origin);
            this.SetParamSimple(map, prefix + "SyncSourceId", this.SyncSourceId);
            this.SetParamSimple(map, prefix + "ExternalId", this.ExternalId);
            this.SetParamObj(map, prefix + "ModelScope.", this.ModelScope);
            this.SetParamArrayObj(map, prefix + "EffectiveAllowedModels.", this.EffectiveAllowedModels);
            this.SetParamObj(map, prefix + "ConsumerInheritModelScope.", this.ConsumerInheritModelScope);
        }
    }
}

