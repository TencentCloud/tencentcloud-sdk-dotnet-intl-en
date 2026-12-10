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

    public class SemanticSkippedOfflineItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Object type: METRIC / MODEL / DIMENSION / ENTITY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemType")]
        public string ItemType{ get; set; }

        /// <summary>
        /// <p>Object ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemId")]
        public long? ItemId{ get; set; }

        /// <summary>
        /// <p>Object name (label first, name as fallback), used for frontend display</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemName")]
        public string ItemName{ get; set; }

        /// <summary>
        /// <p>Skip reason (for example, "The current user does not have Manage permission on this metric. Offline skipped"), a readable message for frontend prompts</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ItemType", this.ItemType);
            this.SetParamSimple(map, prefix + "ItemId", this.ItemId);
            this.SetParamSimple(map, prefix + "ItemName", this.ItemName);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
        }
    }
}

