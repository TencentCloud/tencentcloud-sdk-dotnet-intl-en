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

    public class ModifyFileSystemAutoScaleUpRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// File system ID, which can be obtained through [DescribeCfsFileSystems](https://www.tencentcloud.com/document/product/582/38170?from_cn_redirect=1).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// Scale-up threshold. The valid range is 10–90.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScaleUpThreshold")]
        public ulong? ScaleUpThreshold{ get; set; }

        /// <summary>
        /// Target threshold after scale-up. The valid range is 10–90, and this value must be smaller than `ScaleUpThreshold`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetThreshold")]
        public ulong? TargetThreshold{ get; set; }

        /// <summary>
        /// Rule status. 0: Disabled; 1: Enabled. If this parameter is not passed, the original status is retained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "ScaleUpThreshold", this.ScaleUpThreshold);
            this.SetParamSimple(map, prefix + "TargetThreshold", this.TargetThreshold);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

