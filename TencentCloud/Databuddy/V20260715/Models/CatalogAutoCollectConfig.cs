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

    public class CatalogAutoCollectConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Compute resource ID. Required. After the directory is stored, the collection orchestration verifies the resource, and the collection process verifies resource availability and network.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceGroupId")]
        public string ResourceGroupId{ get; set; }

        /// <summary>
        /// Collection scheduling configuration. Required. Reuses the existing MetaCollectTriggerConfig. After the directory is stored, the existing collection process verifies it.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerConfig")]
        public MetaCollectTriggerConfig TriggerConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceGroupId", this.ResourceGroupId);
            this.SetParamObj(map, prefix + "TriggerConfig.", this.TriggerConfig);
        }
    }
}

