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

    public class ConditionMatch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Image ID match string (choose one of three, and only one can be non-empty).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageIDMatchString")]
        public string ImageIDMatchString{ get; set; }

        /// <summary>
        /// <p>Image name match string (choose one of three, and only one can be non-empty).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageNameMatchString")]
        public string ImageNameMatchString{ get; set; }

        /// <summary>
        /// <p>Image address match string (choose one of three, and only one can be non-empty).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageAddressMatchString")]
        public string ImageAddressMatchString{ get; set; }

        /// <summary>
        /// <p>Match condition. Valid values: EQUALS-equal to/NOT_EQUALS-not equal to/STARTS_WITH-starts with/NOT_STARTS_WITH-does not start with/ENDS_WITH-ends with/NOT_ENDS_WITH-does not end with/CONTAINS-contains/NOT_CONTAINS-does not contain</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchType")]
        public string MatchType{ get; set; }

        /// <summary>
        /// <p>Node ID match string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIDMatchString")]
        public string NodeIDMatchString{ get; set; }

        /// <summary>
        /// <p>Node name match string.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeNameMatchString")]
        public string NodeNameMatchString{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ImageIDMatchString", this.ImageIDMatchString);
            this.SetParamSimple(map, prefix + "ImageNameMatchString", this.ImageNameMatchString);
            this.SetParamSimple(map, prefix + "ImageAddressMatchString", this.ImageAddressMatchString);
            this.SetParamSimple(map, prefix + "MatchType", this.MatchType);
            this.SetParamSimple(map, prefix + "NodeIDMatchString", this.NodeIDMatchString);
            this.SetParamSimple(map, prefix + "NodeNameMatchString", this.NodeNameMatchString);
        }
    }
}

