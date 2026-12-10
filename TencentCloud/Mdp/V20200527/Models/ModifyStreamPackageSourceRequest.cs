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

namespace TencentCloud.Mdp.V20200527.Models
{
    using System.Collections.Generic;

    public class ModifyStreamPackageSourceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Source Id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Modified name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Distinguish between live broadcast and on-demand VOD source types.
        /// Optional values: Live, VOD (on demand)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// source configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageConfs")]
        public SourcePackageConf[] PackageConfs{ get; set; }

        /// <summary>
        /// ADS can return more precise advertisements based on Source Tag information.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceTags")]
        public SourceTag[] SourceTags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "PackageConfs.", this.PackageConfs);
            this.SetParamArrayObj(map, prefix + "SourceTags.", this.SourceTags);
        }
    }
}

