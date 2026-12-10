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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class SmartEraseTaskInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Smart erasing template id.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }

        /// <summary>
        /// Custom parameter for smart erasing. Valid when Definition is set to 0. This parameter is used for highly customized scenarios. We recommend you prioritize using Definition to specify smart erasing parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RawParameter")]
        public RawSmartEraseParameter RawParameter{ get; set; }

        /// <summary>
        /// Custom parameters for smart erasing. When the value of Definition is not 0, this parameter is valid. When certain erasing parameters in this structure are specified, the specified parameters will be used to overwrite those in the smart erasing template. This parameter is used in highly customized scenarios. It is recommended to use only Definition to specify smart erasing parameters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverrideParameter")]
        public OverrideEraseParameter OverrideParameter{ get; set; }

        /// <summary>
        /// Target storage for files. If left blank, it inherits the upper-level OutputStorage value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// Output path of the file, which can be a relative or absolute path.
        /// To define the output path, it must end with `.{format}`. For variable names, please refer to [Filename Variable Explanation](https://www.tencentcloud.com/document/product/862/37039?from_cn_redirect=1).
        /// Relative path example:
        /// <li>Filename_{Variable name}.{format}.</li>
        /// <li>Filename.{format}.</li>
        /// Absolute path example:
        /// <li>/Custom path/Filename_{Variable name}.{format}</li>
        /// 
        /// **Note**: The `BatchProcessMedia` API is currently not supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputObjectPath")]
        public string OutputObjectPath{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamObj(map, prefix + "RawParameter.", this.RawParameter);
            this.SetParamObj(map, prefix + "OverrideParameter.", this.OverrideParameter);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "OutputObjectPath", this.OutputObjectPath);
        }
    }
}

