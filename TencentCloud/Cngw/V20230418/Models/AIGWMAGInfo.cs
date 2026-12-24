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

    public class AIGWMAGInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>MAG ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MagId")]
        public string MagId{ get; set; }

        /// <summary>
        /// <p>MAG name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>MAG description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Model list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNames")]
        public string[] ModelNames{ get; set; }

        /// <summary>
        /// <p>Number of included models.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelCount")]
        public ulong? ModelCount{ get; set; }

        /// <summary>
        /// <p>Number of referenced authorization records.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReferencedByCount")]
        public ulong? ReferencedByCount{ get; set; }

        /// <summary>
        /// <p>Creation time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>Modification time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// <p>Model + provider details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedModels")]
        public AIGWAllowedModel[] AllowedModels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MagId", this.MagId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArraySimple(map, prefix + "ModelNames.", this.ModelNames);
            this.SetParamSimple(map, prefix + "ModelCount", this.ModelCount);
            this.SetParamSimple(map, prefix + "ReferencedByCount", this.ReferencedByCount);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamArrayObj(map, prefix + "AllowedModels.", this.AllowedModels);
        }
    }
}

