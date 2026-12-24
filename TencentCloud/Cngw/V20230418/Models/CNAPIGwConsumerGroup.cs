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

    public class CNAPIGwConsumerGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Group id.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupId")]
        public string ConsumerGroupId{ get; set; }

        /// <summary>
        /// <p>Name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Status: Disable/Enable.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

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
        /// <p>Number of bound consumers.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindCount")]
        public ulong? BindCount{ get; set; }

        /// <summary>
        /// <p>Synchronization status.</p><p>Enumeration values:</p><ul><li>Fail: Failed</li><li>Succes: Succeeded</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncStatus")]
        public string SyncStatus{ get; set; }

        /// <summary>
        /// <p>Resource type.</p><p>Enumeration values:</p><ul><li>Public: Public</li><li>Private: Private</li><li>SourceDeleted: Source deleted</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public string SourceType{ get; set; }

        /// <summary>
        /// <p>Synchronization version.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncedVersion")]
        public string SyncedVersion{ get; set; }

        /// <summary>
        /// <p>Read-only external identifier of the retained organization department. Returned only for SoftDeleted objects. Used for subsequent deletion checks and not displayed on the basic information page.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalId")]
        public string ExternalId{ get; set; }

        /// <summary>
        /// <p>Available scope of models in the group.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelScope")]
        public AIGWModelScope ModelScope{ get; set; }

        /// <summary>
        /// <p>Effective model + provider details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EffectiveAllowedModels")]
        public AIGWAllowedModel[] EffectiveAllowedModels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ConsumerGroupId", this.ConsumerGroupId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "BindCount", this.BindCount);
            this.SetParamSimple(map, prefix + "SyncStatus", this.SyncStatus);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "SyncedVersion", this.SyncedVersion);
            this.SetParamSimple(map, prefix + "ExternalId", this.ExternalId);
            this.SetParamObj(map, prefix + "ModelScope.", this.ModelScope);
            this.SetParamArrayObj(map, prefix + "EffectiveAllowedModels.", this.EffectiveAllowedModels);
        }
    }
}

