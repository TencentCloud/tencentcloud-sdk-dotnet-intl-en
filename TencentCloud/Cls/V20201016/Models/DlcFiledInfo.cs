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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class DlcFiledInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Field name in the cls log</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsField")]
        public string ClsField{ get; set; }

        /// <summary>
        /// <p>Column name of the data lake computing service table</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DlcField")]
        public string DlcField{ get; set; }

        /// <summary>
        /// <p>Data lake computing service field Type</p><p>Enumeration value:</p><ul><li>int|string|struct: See <a href="https://www.tencentcloud.com/document/product/1342/53778?from_cn_redirect=1#Column">Type definition in DLC Column</a></li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DlcFieldType")]
        public string DlcFieldType{ get; set; }

        /// <summary>
        /// <p>Parsing failure padding field</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FillField")]
        public string FillField{ get; set; }

        /// <summary>
        /// <p>Whether to disable</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disable")]
        public bool? Disable{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClsField", this.ClsField);
            this.SetParamSimple(map, prefix + "DlcField", this.DlcField);
            this.SetParamSimple(map, prefix + "DlcFieldType", this.DlcFieldType);
            this.SetParamSimple(map, prefix + "FillField", this.FillField);
            this.SetParamSimple(map, prefix + "Disable", this.Disable);
        }
    }
}

