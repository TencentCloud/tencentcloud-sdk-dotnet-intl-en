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

    public class RuleContentMemShellScan : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Logical operator for memory trojan scan rule matching fields</p><p>Valid values:</p><ul><li>0: and, all filled regular expressions must be matched</li><li>1: or, any filled regular expression must be matched</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogicalSymbol")]
        public long? LogicalSymbol{ get; set; }

        /// <summary>
        /// <p>Regular expression for class name matching</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClassNameRegexp")]
        public string ClassNameRegexp{ get; set; }

        /// <summary>
        /// <p>Regular expression for parent class name matching</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuperClassNameRegexp")]
        public string SuperClassNameRegexp{ get; set; }

        /// <summary>
        /// <p>Regular expression for inherited interface matching</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InterfacesRegexp")]
        public string InterfacesRegexp{ get; set; }

        /// <summary>
        /// <p>Regular expression for annotation matching</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnnotationsRegexp")]
        public string AnnotationsRegexp{ get; set; }

        /// <summary>
        /// <p>Class loader to which it belongs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoaderClassNameRegexp")]
        public string LoaderClassNameRegexp{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LogicalSymbol", this.LogicalSymbol);
            this.SetParamSimple(map, prefix + "ClassNameRegexp", this.ClassNameRegexp);
            this.SetParamSimple(map, prefix + "SuperClassNameRegexp", this.SuperClassNameRegexp);
            this.SetParamSimple(map, prefix + "InterfacesRegexp", this.InterfacesRegexp);
            this.SetParamSimple(map, prefix + "AnnotationsRegexp", this.AnnotationsRegexp);
            this.SetParamSimple(map, prefix + "LoaderClassNameRegexp", this.LoaderClassNameRegexp);
        }
    }
}

