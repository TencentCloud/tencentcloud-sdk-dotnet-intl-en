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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class WebhookAssetScope : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Asset scope type (aligned with NotifyAssetRange)<br>Enumeration values:<br>1: All hosts (removable)<br>2: Selected hosts<br>3: Select by tag</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetRange")]
        public long? AssetRange{ get; set; }

        /// <summary>
        /// <p>List of selected host QUUIDs. It takes effect only when AssetRange=2.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// <p>List of excluded host QUUIDs. It takes effect only when AssetRange=1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludedInstanceIds")]
        public string[] ExcludedInstanceIds{ get; set; }

        /// <summary>
        /// <p>Security center tag ID list. It takes effect only when AssetRange=3.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public long?[] TagIds{ get; set; }

        /// <summary>
        /// <p>Tencent Cloud tag list. It takes effect only when AssetRange=3<br>Input limit: When AssetRange=3, TagIds and CloudTags cannot be empty at the same time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudTags")]
        public string[] CloudTags{ get; set; }

        /// <summary>
        /// <p>Project ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectIds")]
        public ulong?[] ProjectIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetRange", this.AssetRange);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamArraySimple(map, prefix + "ExcludedInstanceIds.", this.ExcludedInstanceIds);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamArraySimple(map, prefix + "CloudTags.", this.CloudTags);
            this.SetParamArraySimple(map, prefix + "ProjectIds.", this.ProjectIds);
        }
    }
}

