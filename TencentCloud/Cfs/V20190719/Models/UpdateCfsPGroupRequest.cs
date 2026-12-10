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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class UpdateCfsPGroupRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Permission group ID, which can be obtained through the [DescribeCfsPGroups API](https://www.tencentcloud.com/document/api/582/38157?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PGroupId")]
        public string PGroupId{ get; set; }

        /// <summary>
        /// Permission group name. It supports 1–64 characters and can only include Chinese characters, letters, digits, underscores, or hyphens.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Permission group description information. It supports 1–255 characters. Name and Descinfo cannot be empty at the same time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DescInfo")]
        public string DescInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PGroupId", this.PGroupId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DescInfo", this.DescInfo);
        }
    }
}

