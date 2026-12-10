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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class ConfigureMNGPreviewRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Mini game appid.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// <p>Action type. Valid values: 1: Set; 2: Cancel.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionType")]
        public long? ActionType{ get; set; }

        /// <summary>
        /// <p>Mini game version ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPVersionId")]
        public long? MNPVersionId{ get; set; }

        /// <summary>
        /// <p>Platform ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// <p>Preview path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewEntrancePath")]
        public string PreviewEntrancePath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "ActionType", this.ActionType);
            this.SetParamSimple(map, prefix + "MNPVersionId", this.MNPVersionId);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "PreviewEntrancePath", this.PreviewEntrancePath);
        }
    }
}

